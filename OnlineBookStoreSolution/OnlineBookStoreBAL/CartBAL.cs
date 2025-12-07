using OnlineBookStoreBE.Cart;
using OnlineBookStoreDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBAL
{
    public class CartBAL
    {
        public CartDAL objCartDAL;

        public CartBAL()
        {
            objCartDAL = new CartDAL();
        }
        public InsertCartResponseBE InsertCart(InsertCartRequestBE request)
        {
            InsertCartResponseBE response = objCartDAL.InsertCart(request);
            return response;
        }

        public List<GetAllCartDetailsResponseBE> GetAllCartDetails(GetAllCartDetailsRequestBE request)
        {
            return objCartDAL.GetAllCartDetails(request);
        }

        public DeleteCartItemResponseBE DeleteCartItem (DeleteCartItemRequestBE request)
        {
            return objCartDAL.DeleteCartItem(request);
        }

        public UpdateCartBookValueResponseBE UpdateCartBookValue(UpdateCartBookValueRequestBE request)
        {
            return objCartDAL.UpdateCartBookValue(request);
        }
    }
}
