using Repository_DBFirst;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NivelAccesDate_DBFirst
{
    public class ContentAccessor
    {
        public List<content> GetAllContent()
        {
            using (var context = new Lab3_DBEntities())
            {
                return context.content.ToList();
            }
        }

        public List<content> GetContentByAuthor(int authorId)
        {
            using (var context = new Lab3_DBEntities())
            {
                return context.content
                              .Where(c => c.author_id == authorId)
                              .ToList();
            }
        }

        public content GetContentById(int contentId)
        {
            using (var context = new Lab3_DBEntities())
            {
                return context.content.FirstOrDefault(c => c.id == contentId);
            }
        }
    }
}
