using System;
using System.Data;
using System.Data.SqlClient;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Data
{
    public class ProductRepository
    {
        private const string Scope = @"(SELECT s.ShopId FROM Shops s JOIN Users u ON u.UserId=s.OwnerId
            WHERE s.ShopId=@shop AND u.UserId=@user AND u.Status='Active' AND u.Role='ShopOwner')";

        private SqlParameter[] Parameters(params SqlParameter[] extra)
        {
            ShopOwner owner = Session.CurrentUser as ShopOwner;
            if (owner == null) throw new UnauthorizedAccessException();
            var args = new System.Collections.Generic.List<SqlParameter>(extra);
            args.Add(new SqlParameter("@shop", owner.ShopId));
            args.Add(new SqlParameter("@user", owner.UserId));
            return args.ToArray();
        }

        public DataTable Categories()
        {
            return DbHelper.ExecuteQuery("SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName");
        }

        public DataTable Products()
        {
            return DbHelper.ExecuteQuery(@"SELECT p.ProductId, p.ProductName, p.Brand, c.CategoryName,
                p.Price, p.Stock, p.MinStock, p.CategoryId FROM Products p
                JOIN Categories c ON c.CategoryId=p.CategoryId WHERE p.ShopId=" + Scope +
                " ORDER BY p.ProductId", Parameters());
        }

        public bool Save(int id, string name, string brand, int category, decimal price, int stock, int minimum)
        {
            if (String.IsNullOrWhiteSpace(name) || price <= 0 || stock < 0 || minimum < 0)
                throw new ArgumentException("Check name, price and stock.");
            string sql = id == 0 ?
                @"INSERT INTO Products (ShopId,ProductName,Brand,CategoryId,Price,Stock,MinStock)
                  SELECT @shop,@name,@brand,@category,@price,@stock,@min WHERE @shop=" + Scope :
                @"UPDATE Products SET ProductName=@name, Brand=@brand, CategoryId=@category,
                  Price=@price, Stock=@stock, MinStock=@min WHERE ProductId=@id AND ShopId=" + Scope;
            return DbHelper.ExecuteNonQuery(sql, Parameters(new SqlParameter("@id",id),
                new SqlParameter("@name",name), new SqlParameter("@brand",brand),
                new SqlParameter("@category",category), new SqlParameter("@price",price),
                new SqlParameter("@stock",stock), new SqlParameter("@min",minimum))) == 1;
        }

        public bool Delete(int id)
        {
            return DbHelper.ExecuteNonQuery("DELETE FROM Products WHERE ProductId=@id AND ShopId="+Scope,
                Parameters(new SqlParameter("@id",id))) == 1;
        }

        public DataTable Sales()
        {
            return DbHelper.ExecuteQuery(@"SELECT o.OrderId, o.OrderDate, p.ProductName, i.Quantity,
                i.UnitPrice, i.Quantity*i.UnitPrice AS Amount FROM OrderItems i
                JOIN Orders o ON o.OrderId=i.OrderId JOIN Products p ON p.ProductId=i.ProductId
                WHERE p.ShopId="+Scope+" ORDER BY o.OrderDate DESC",Parameters());
        }
    }
}