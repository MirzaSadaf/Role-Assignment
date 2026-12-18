using System;
using System.Data;
using System.Data.SqlClient;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Data
{
    public static class Marketplace
    {
        private const string AdminCheck = @"EXISTS (SELECT 1 FROM Users WHERE UserId=@actor
            AND Role='SuperAdmin' AND Status='Active')";

        private static SqlParameter Actor<T>() where T : User
        {
            var actor = Session.CurrentUser as T;
            if (actor == null) throw new UnauthorizedAccessException();
            return new SqlParameter("@actor", actor.UserId);
        }

        public static DataTable Categories()
        {
            return DbHelper.ExecuteQuery(@"SELECT c.CategoryId AS ID,c.CategoryName AS Category,
                COUNT(p.ProductId) AS Products FROM Categories c LEFT JOIN Products p
                ON p.CategoryId=c.CategoryId WHERE " + AdminCheck +
                " GROUP BY c.CategoryId,c.CategoryName ORDER BY c.CategoryName",Actor<SuperAdmin>());
        }

        public static bool SaveCategory(int id,string name)
        {
            name = (name ?? "").Trim();
            if(name.Length<1 || name.Length>50) return false;
            string sql = id==0 ? "INSERT INTO Categories(CategoryName) SELECT @name WHERE " :
                "UPDATE Categories SET CategoryName=@name WHERE CategoryId=@id AND ";
            return DbHelper.ExecuteNonQuery(sql+AdminCheck,Actor<SuperAdmin>(),
                new SqlParameter("@id",id),new SqlParameter("@name",name))==1;
        }

        public static bool RemoveCategory(int id)
        {
            return DbHelper.ExecuteNonQuery(@"DELETE FROM Categories WHERE CategoryId=@id AND
                NOT EXISTS(SELECT 1 FROM Products WHERE CategoryId=@id) AND "+AdminCheck,
                Actor<SuperAdmin>(),new SqlParameter("@id",id))==1;
        }

        public static DataTable Reviews(int product)
        {
            return DbHelper.ExecuteQuery(@"SELECT r.CustomerId, u.FullName AS Customer, r.Rating,
                r.Comment, r.ReviewDate AS Posted FROM Reviews r JOIN Users u ON u.UserId=r.CustomerId
                WHERE r.ProductId=@product ORDER BY r.ReviewDate DESC",new SqlParameter("@product",product));
        }

        public static void Rate(int product,int rating,string comment)
        {
            if(rating<1 || rating>5 || comment==null || comment.Length>300)
                throw new ArgumentException("Invalid rating or comment.");
            DbHelper.ExecuteNonQuery(@"SET XACT_ABORT ON;
                BEGIN TRANSACTION;
                IF NOT EXISTS (SELECT 1 FROM Users WHERE UserId=@actor AND Role='Customer' AND Status='Active')
                    THROW 51000, 'Account unavailable.', 1;
                UPDATE Reviews WITH (UPDLOCK,SERIALIZABLE) SET Rating=@rating, Comment=@comment,
                    ReviewDate=GETDATE() WHERE CustomerId=@actor AND ProductId=@product;
                IF @@ROWCOUNT=0
                    INSERT INTO Reviews(CustomerId,ProductId,Rating,Comment) VALUES(@actor,@product,@rating,@comment);
                COMMIT;",Actor<Customer>(),new SqlParameter("@product",product),
                new SqlParameter("@rating",rating),new SqlParameter("@comment",comment.Trim()));
        }

        public static decimal Total()
        {
            return Convert.ToDecimal(DbHelper.ExecuteScalar("SELECT ISNULL(SUM(TotalAmount),0) FROM Orders WHERE "+
                AdminCheck,Actor<SuperAdmin>()));
        }

        public static DataTable Sales(DateTime start,DateTime end)
        {
            if(start.Date>end.Date) throw new ArgumentException("Select a valid date range.");
            var from=new SqlParameter("@from",start.Date);
            var until=new SqlParameter("@until",end.Date.AddDays(1));
            if(Session.CurrentUser is SuperAdmin)
                return DbHelper.ExecuteQuery(@"WITH Totals AS (
                    SELECT p.ShopId,COUNT(DISTINCT o.OrderId) AS Orders,SUM(CAST(i.Quantity AS bigint)) AS Units,
                    SUM(i.Quantity*i.UnitPrice) AS Sales FROM Orders o JOIN OrderItems i ON i.OrderId=o.OrderId
                    JOIN Products p ON p.ProductId=i.ProductId WHERE o.OrderDate>=@from AND o.OrderDate<@until
                    GROUP BY p.ShopId)
                    SELECT s.ShopName AS Shop,ISNULL(t.Orders,0) AS Orders,ISNULL(t.Units,0) AS Units,
                    ISNULL(t.Sales,0) AS Sales, CAST(ROUND(ISNULL(t.Sales,0)*0.05,2) AS decimal(19,2)) AS Commission
                    FROM Shops s LEFT JOIN Totals t ON t.ShopId=s.ShopId WHERE "+AdminCheck+
                    " ORDER BY Sales DESC,s.ShopName",Actor<SuperAdmin>(),from,until);
            return DbHelper.ExecuteQuery(@"SELECT o.OrderId, o.OrderDate AS Placed, c.FullName AS Customer,
                p.ProductName AS Product, i.Quantity,i.UnitPrice AS Price,i.UnitPrice*i.Quantity AS Sales
                FROM Orders o JOIN OrderItems i ON o.OrderId=i.OrderId JOIN Products p ON i.ProductId=p.ProductId
                JOIN Shops s ON s.ShopId=p.ShopId JOIN Users u ON s.OwnerId=u.UserId JOIN Users c ON c.UserId=o.CustomerId
                WHERE u.UserId=@actor AND u.Role='ShopOwner' AND u.Status='Active' AND o.OrderDate>=@from
                AND o.OrderDate<@until ORDER BY o.OrderDate DESC",Actor<ShopOwner>(),from,until);
        }
    }
}