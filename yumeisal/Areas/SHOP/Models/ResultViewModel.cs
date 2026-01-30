namespace yumeisal.Areas.SHOP.Models
{
    public class ResultViewModel<T>
    {
        public ResultViewModel() { }

        public ResultViewModel(bool success, string message, T result)
        {
            this.success = success;
            this.message = message;
            this.result = result;
        }
        public bool success { get; set; }
        public string message { get; set; }
        public T result { get; set; }
    }
}
