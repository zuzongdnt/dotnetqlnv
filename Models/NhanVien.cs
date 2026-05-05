using System;
using System.Collections.Generic;

namespace btsqlqlsv.Models;

public partial class NhanVien
{
    public int Id { get; set; }

    public string? HoTen { get; set; }

    public string? Email { get; set; }

    public decimal? Luong { get; set; }

    public string? HinhAnh { get; set; }
}
