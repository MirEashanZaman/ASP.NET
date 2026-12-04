namespace FirstMVC.Data.Entities

{
    public partial class Major
    {
        public decimal PerCreditFee
        {
            get
            {
                return TotalTuitionFee / TotalCredit;
            }
        }
    }
}
