using System;
using System.Collections.Generic;

namespace ConsoleApp13;

public partial class Author
{
    public int CodeAuthor { get; set; }

    public string? NameAuthor { get; set; }

    public int? Birthday { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
