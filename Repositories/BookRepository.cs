using BookApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace BookApi.Repositories{
    public class BookRepository{
        private static List<Book> books = new List<Book>(){
            new Book {Id = 1, Title = "First", Author = "A"},
            new Book { Id = 2, Title = "Second", Author = "B"}
        };

        public List<Book> GetAll() => books;
       
       public Book? GetById(int Id) => books.FirstOrDefault(b => b.Id == Id);

       public void Add(Book book){
        book.Id = books.Max(b => b.Id) + 1;
        books.Add(book);
       }

       public void Update( Book updatedBook){
        int index = books.FindIndex((b) => b.Id == updatedBook.Id);
        if(index != -1){
            books[index] = updatedBook;
        }
       }

       public void Delete(int Id){
        Book book = books.FirstOrDefault(b => b.Id == Id);

        if(book != null){
            books.Remove(book);
        }
       }
    }
}