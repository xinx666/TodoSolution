using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo.Core.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void Add_IncreasesCount()
        {
            var list = new TodoList();
            list.Add(" task ");
            Assert.Equal(1, list.Count);
            Assert.Equal("task", list.Items.First().Title);
        }
        [Fact]
        public void Remove_ById_Works()
        {
            var list = new TodoList();
            var item = list.Add("a");
            Assert.True(list.Remove(item.Id));
            Assert.Equal(0, list.Count);
        }
        [Fact]
        public void Find_ReturnsMatches()
        {
            var list = new TodoList();
            list.Add("Buy milk");
            list.Add("Read book");
            var found = list.Find("buy").ToList();
            Assert.Single(found);
            Assert.Equal("Buy milk", found[0].Title);
        }

        [Fact]
        public void SaveAndLoad_PreservesData()
        {
           
            string tempFile = Path.GetTempFileName();

            var originalList = new TodoList();
            var item = originalList.Add("Test persistence");
            item.MarkDone(); 
            var originalId = item.Id;

     
            originalList.Save(tempFile);

           
            var newList = new TodoList();
            newList.Load(tempFile);

            
            Assert.Equal(1, newList.Count);

            var loadedItem = newList.Items.First();

            Assert.Equal("Test persistence", loadedItem.Title);
            Assert.Equal(originalId, loadedItem.Id); 
            Assert.True(loadedItem.IsDone); 

      
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }
}
