using Balta.SharedContext;

namespace Balta.ContentContext
{
    public class Module : Base
    {
        public Module()
        {
            Lectures = new List<Lecture>(); 
        }

        public int Order { get; set; } //Ordem dos módulos
        public string Title { get; set; } //Titulo dos módulos
        public IList<Lecture> Lectures { get; set; }
    }

}