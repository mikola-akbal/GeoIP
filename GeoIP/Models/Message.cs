using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GeoIP.Models
{
	public class Message
	{
		public Int64 Id { get; set; }

		public string Author { get; set; }

		public string Body { get; set; }

		public DateTime Time { get; set; }







		public static void Write(string Author, string Message)
		{
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				Message NewMessage = new Message();
				NewMessage.Author = Author;
				NewMessage.Body = Message;
				NewMessage.Time = DateTime.UtcNow.ToLocalTime();
				dbContext.Entry(NewMessage).State = EntityState.Added;
				dbContext.SaveChanges();
			}
		}

		public static async Task WriteAsync(string Author, string Message)
		{
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				Message NewMessage  = new Message();
				NewMessage.Author = Author;
				NewMessage.Body = Message;
				NewMessage.Time = DateTime.UtcNow.ToLocalTime();
				dbContext.Entry(NewMessage).State = EntityState.Added;
				await dbContext.SaveChangesAsync();
			}
		}

		public static void WriteException(string Author, Exception Exception)
		{
			Exception CurrentException = Exception;
			UInt64 StackIndex = 0;
			while (CurrentException != null)
			{
				Message.Write(Author, $"Thread {Thread.CurrentThread.ManagedThreadId}. Exception.\r\nStackIndex {StackIndex}.\r\nType = {Exception.GetType().Name}.\r\nMessage = \"{Exception.Message}\".\r\nStackTrace = \"{Exception.StackTrace}\".");

				CurrentException = CurrentException.InnerException;
				StackIndex++;
			}
		}

		public static void WriteDbUpdateException(string Author, DbUpdateException DbUpdateException)
		{
			string message = $"Thread {Thread.CurrentThread.ManagedThreadId}. DbUpdateException.\r\nEntries.Count = {DbUpdateException.Entries.Count}";

			if (DbUpdateException.Entries.Count > 0)
			{
				message += $"\r\nEntries:\r\n";

				UInt32 Index = 0;
				foreach (var Entry in DbUpdateException.Entries)
				{
					message += $"Entry {Index}. Type = {Entry.Entity.GetType().Name}.";
					Index++;
				}
			}

			Message.Write(Author, message);
		}
	}

	public class MessageConfiguration : IEntityTypeConfiguration<Message>
	{
		public void Configure(EntityTypeBuilder<Message> builder)
		{
			builder.Property(p => p.Author).HasColumnType("NVARCHAR(MAX)");
			builder.Property(p => p.Body).HasColumnType("NVARCHAR(MAX)");

			// Точность нужна для упорядочивания в списке
			builder.Property(p => p.Time).HasColumnType("DATETIME2(7)");
		}
	}
}
