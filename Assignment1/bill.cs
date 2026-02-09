namespace Assignment1
{
    public class clsbill
    {
        
        private decimal _totatval;
        
        
        
        public clsbill(decimal TotalVal)
        {
            
            this._totatval=TotalVal;
        }

        public decimal BillAmount
        {

            get
            {
                if (this._totatval > 500)
                {
                    decimal discount = _totatval * 0.20m;

                    return _totatval - discount;
                }
                else if (this._totatval <= 499 && this._totatval >=300 )
                {
                    decimal discount = _totatval * 0.10m;
                    return _totatval - discount;
                }
                else
                {
                    return _totatval;
                }
            }
            
        }


    }
}
