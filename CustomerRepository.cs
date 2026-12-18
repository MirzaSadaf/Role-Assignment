using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Data
{
    public class CartLine
    {
        public int ProductId { get; set; }
        public string Product { get; set; }
        public string Shop { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Amount { get { return Price * Quantity; } }
    }

    public class CustomerRepository
    {
        private int CustomerId
        {
            get
            {
                Customer user = Session.CurrentUser as Customer;
                if (user == null) throw new UnauthorizedAccessException();
                return user.UserId;
            }
        }

        public DataTable Catalog()
        {
            return DbHelper.ExecuteQuery(@"SELECT p.ProductId, p.ProductName AS Product, p.Brand,
                c.CategoryName AS Category, s.ShopName AS Shop, p.Price, p.Stock, p.AddedOn,
                ISNULL((SELECT CAST(AVG(CAST(r.Rating AS decimal(5,2))) AS decimal(4,1))
                    FROM Reviews r WHERE r.ProductId=p.ProductId),0) AS Rating
                FROM Products p JOIN Categories c ON c.CategoryId=p.CategoryId
                JOIN Shops s ON s.ShopId=p.ShopId JOIN Users u ON u.UserId=s.OwnerId
                WHERE u.Status='Active' AND u.Role='ShopOwner' ORDER BY p.ProductName");
        }

        public DataTable Orders()
        {
            return DbHelper.ExecuteQuery(@"SELECT OrderId,OrderDate,TotalAmount FROM Orders
                WHERE CustomerId=@id ORDER BY OrderId DESC",new SqlParameter("@id",CustomerId));
        }

        public DataTable Items(int orderId)
        {
            return DbHelper.ExecuteQuery(@"SELECT p.ProductName AS Product,s.ShopName AS Shop,
                i.Quantity, i.UnitPrice AS Price, i.Quantity*i.UnitPrice AS Amount
                FROM OrderItems i JOIN Orders o ON o.OrderId=i.OrderId
                JOIN Products p ON p.ProductId=i.ProductId JOIN Shops s ON s.ShopId=p.ShopId
                WHERE o.CustomerId=@id AND o.OrderId=@order ORDER BY i.OrderItemId",
                new SqlParameter("@id",CustomerId),new SqlParameter("@order",orderId));
        }

        public int Checkout(IEnumerable<CartLine> cart)
        {
            var lines = cart.OrderBy(x => x.ProductId).ToList();
            int customer = CustomerId;
            if (lines.Count == 0 || lines.Any(x => x.Quantity < 1 || x.Price < 0))
                throw new InvalidOperationException("Check the cart quantities.");
            decimal total = lines.Sum(x => x.Amount);
            if (total > 9999999999.99m)
                throw new InvalidOperationException("Please split this purchase into smaller orders.");

            using (SqlConnection con = DbHelper.GetConnection())
            {
                con.Open();
                // Disposing an uncommitted transaction rolls every change back.
                using (SqlTransaction tx = con.BeginTransaction())
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"INSERT INTO Orders(CustomerId,TotalAmount)
                        OUTPUT INSERTED.OrderId SELECT UserId,@total FROM Users WITH (HOLDLOCK)
                        WHERE UserId=@user AND Role='Customer' AND Status='Active'";
                    cmd.Parameters.AddWithValue("@user",customer);
                    cmd.Parameters.AddWithValue("@total",total);
                    object result = cmd.ExecuteScalar();
                    if (result == null) throw new InvalidOperationException("Customer account unavailable.");
                    int order = (int)result;
                    foreach (CartLine line in lines)
                    {
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@id",line.ProductId);
                        cmd.Parameters.AddWithValue("@qty",line.Quantity);
                        cmd.Parameters.AddWithValue("@price",line.Price);
                        cmd.Parameters.AddWithValue("@order",order);
                        cmd.Parameters.AddWithValue("@name",line.Product);
                        cmd.CommandText = @"UPDATE p SET Stock=p.Stock-@qty FROM Products p
                            JOIN Shops s ON s.ShopId=p.ShopId JOIN Users u ON u.UserId=s.OwnerId
                            WHERE p.ProductId=@id AND p.Stock>=@qty AND p.Price=@price
                            AND p.ProductName=@name AND u.Status='Active' AND u.Role='ShopOwner'";
                        if (cmd.ExecuteNonQuery()!=1)
                            throw new InvalidOperationException(line.Product +
                                " changed or is unavailable. Remove it and check the updated catalog.");
                        cmd.CommandText = @"INSERT INTO OrderItems(OrderId,ProductId,Quantity,UnitPrice)
                            SELECT @order,ProductId,@qty,Price FROM Products WHERE ProductId=@id";
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                    return order;
                }
            }
        }
    }
}
