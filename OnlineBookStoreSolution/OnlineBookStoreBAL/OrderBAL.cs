using OnlineBookStoreBE.Order;
using OnlineBookStoreBE.Supplier;
using OnlineBookStoreDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBAL
{
    public class OrderBAL
    {
        public OrderDAL objDAL;
        public OrderBAL()
        {
            objDAL = new OrderDAL();
        }

        public InsertOrderResponseBE InsertOrder(InsertOrderRequestBE request)
        {
            return objDAL.InsertOrder(request);
        }

        public GetOrderResponseBE GetOrder(GetOrderRequestBE request)
        {
            return objDAL.GetOrder(request);
        }

        public List<GetAllOrdersResponseBE> GetAllOrders(GetAllOrdersRequestBE request)
        {
            return objDAL.GetAllOrders(request);
        }

        public List<GetSupplierOrderResponseBE> GetSupplierOrders(GetSupplierOrderRequestBE request)
        {
            return objDAL.GetSupplierOrders(request);
        }

        public List<GetAllorderStatusResponseBE> GetAllOrdersStatus()
        {
            return objDAL.GetAllOrdersStatus();
        }

        public UpdateOrderStatusResponseBE UpdateOrderStatus(UpdateOrderStatusRequestBE request)
        {
            return objDAL.UpdateOrderStatus(request);
        }
    }
}
