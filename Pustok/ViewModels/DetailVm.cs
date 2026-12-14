using Pustok.Models;

namespace Pustok.ViewModels
{
    public class DetailVm
    {
        public Book Book { get; set; }
        public List<Book> RelatedBooks { get; set; } = new();
    }
}
