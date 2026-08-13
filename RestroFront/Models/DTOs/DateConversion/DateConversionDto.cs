using System;
using System.Collections.Generic;
using System.Text;

public class DateConversionDto
{
    public int BSYear { get; set; }
    public byte BSMonth { get; set; }
    public byte BSDay { get; set; }

    public string FiscalYear { get; set; } = string.Empty;
}