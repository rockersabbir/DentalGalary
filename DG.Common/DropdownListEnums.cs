using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DG.Common
{
    public enum EnumPfiCatagory
    {
        Indent,
        PFI
    }
    public enum EnumPaymentTerm
    {
        At_90_Days_from_the_date_of_BL,
        At_60_Days_from_the_date_of_BL,       
        At_120_Days_from_the_date_of_BL,
        At_sight        
    }
    public enum EnumIncoterms
    {
        CFR,
        CPT,
        CPT_CFR,
        FOB,
        DP,
        TT,
        FCA,
        CIF,
        CIP,
        EXW
    }
    public enum EnumTransactionType
    {
        //Loan_In,
        //Loan_Out,
        Sales,
        Due,
        Sample,        
        Purchase
    }
    public enum EnumTransactionTypeForSearch
    {
        //Loan_In=1,
        //Loan_Out,
        Sample,
        Sales,
        Purchase,
        Stock_In,
        Stock_Out
    }
    public enum EnumLoanReturnType
    {
        By_Amount,
        By_Product
    }
    public enum EnumFrequencyDropdownlist
    {
        Monthly=1,
        Quarterly=3,
        Half_Yearly=6,
        Yearly=12
    }

    public enum EnumCrTaskName
    {
        Performer,
        DCR_Contact,
        CR_Contact,
        Independent_Assessor
    }
    public enum EnumStockAdjust
    {
        Stock_In,
        Stock_Out
    }
    public enum EnumDaysLateTypeStatus
    {
        Greater_than,
        Equal,
        Less_than

    }
}
