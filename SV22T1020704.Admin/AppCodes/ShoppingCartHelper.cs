using SV22T1020704.Models.Sales;
using System.Runtime.InteropServices;

namespace SV22T1020704.Admin
{
    /// <summary>
    /// Lớp cung cấp các hàm tiện ích/chức năng liên quan đến giỏ hàng
    /// (giỏ hàng lưu trong session)
    /// </summary>
    public static class ShoppingCartHelper
    {
        /// <summary>
        /// Tên biến để lưu giỏ hàng vào session
        /// </summary>
        private const string CART = "ShoppingCart";

        //Lấy giỏ hàng từ session(nếu giỏ hàng chưa có thì tạo giỏ hàng rỗng)
        public static List<OrderDetailViewInfo> GetShoppingCart()
        {
            var cart = ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(CART);
            if(cart == null)
            {
                cart = new List<OrderDetailViewInfo>();
                ApplicationContext.SetSessionData(CART, cart);
            }
            return cart;
        }

        //Thêm giỏ hàng
        public static void AddItemToCart(OrderDetailViewInfo data)
        {
            var cart = GetShoppingCart();
            var existItem = cart.Find(m => m.ProductID == data.ProductID);
            if(existItem == null)
            {
                cart.Add(data);
            }
            else
            {
                existItem.Quantity += data.Quantity;
                existItem.SalePrice = data.SalePrice;
            }
            ApplicationContext.SetSessionData(CART, cart);
        }

        public static void UpdateCartItem(int productID, int quantity, decimal salePrice)
        {
            var cart = GetShoppingCart();

            var existItem = cart.Find(m => m.ProductID == productID);
            if(existItem != null)
            {
                existItem.Quantity = quantity;
                existItem.SalePrice = salePrice;

                ApplicationContext.SetSessionData(CART, cart);
            }    
        }

        //Xóa một mặt hàng khỏi giỏ
        public static void RemoveItemFormCart(int productID)
        {
            var cart = GetShoppingCart();
            int index = cart.FindIndex(m => m.ProductID == productID);
            if(index >= 0)
            {
                cart.RemoveAt(index);
                ApplicationContext.SetSessionData(CART, cart);
            }    
        }
        //Xóa giỏ hàng
        public static void ClearCart()
        {
            var cart = new List<OrderDetailViewInfo>();
            ApplicationContext.SetSessionData(CART, cart);
        }
    }
}
