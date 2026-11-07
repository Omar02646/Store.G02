using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class ProductSpecificationsParemeters
    {

        public int? brandId { get; set; }
        public int? typeId { get; set; }
        public string? sort { get; set; }
        public string? search { get; set; }
   

        private int _pageIndex=1;
        private int _pageSize=5;

        public int PageSize
        {
            get { return _pageSize; }
            set { _pageSize = value; }
        }


        public int PageIndex
        {
            get { return _pageIndex=1; }
            set { _pageIndex = value; }
        }


    }
}
