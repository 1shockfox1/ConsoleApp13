using System;
using System.Collections.Generic;

namespace ConsoleApp13;

public partial class Book
{
    public string CodeBook { get; set; } = null!;

    public string? TitleBook { get; set; }

    public int? CodeAuthor { get; set; }

    public int? Pages { get; set; }

    public int CodePublish { get; set; }

    public virtual Author? CodeAuthorNavigation { get; set; }

    public virtual PublishingHouse CodePublishNavigation { get; set; } = null!;
}
