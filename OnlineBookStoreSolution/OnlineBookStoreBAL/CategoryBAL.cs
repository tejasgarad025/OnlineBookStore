using OnlineBookStoreBE.Category;
using OnlineBookStoreBE.Supplier;
using OnlineBookStoreDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineBookStoreBAL
{
    public class CategoryBAL
    {
        public CategoryDAL objCategoryDAl;

        public CategoryBAL()
        {
            objCategoryDAl = new CategoryDAL();
        }
        public InsertCategoryResponseBE InsertCategory(InsertCategoryRequestBE request)
        {
            InsertCategoryResponseBE response = objCategoryDAl.InsertCategory(request);
            return response;
        }

        public List<GetAllCategoriesResponseBE> GetAllCategories()
        {
            List<GetAllCategoriesResponseBE> response = objCategoryDAl.GetAllCategories();
            return response;
        }

    }
}
