

public class ImportMenuExcelResponse
{

    public int HeadersImported { get; set; }

    public int MenusImported { get; set; }

    public int VariationsImported { get; set; }

    public int AddonsImported { get; set; }

    public int ToppingsImported { get; set; }


    public List<string> Errors { get; set; }
        = new();

}