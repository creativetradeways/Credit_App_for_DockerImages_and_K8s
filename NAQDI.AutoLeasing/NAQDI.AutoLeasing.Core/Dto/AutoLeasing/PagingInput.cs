using NAQDI.AutoLeasing.Core.Dto.IDto;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing
{
    public class PagingInput : IPagingInput
    {
        private int _pageNumber;
        private int _pageSize;
        private string _orderByField;
        private string _orderType;

        public int PageNumber { get => _pageNumber == 0 ? 1 : _pageNumber; set => _pageNumber = value; }
        public int PageSize { get => _pageSize == 0 ? 10 : _pageSize; set => _pageSize = value; }
        public string OrderByField { get => string.IsNullOrEmpty(_orderByField) ? "Id" : _orderByField; set => _orderByField = value; }
        public string OrderType { get => string.IsNullOrEmpty(_orderType) ? "asc" : _orderType; set => _orderType = value; }
        public string Filter { get; set; }
        public string HiddenFilter { get; set; }
    }
}

