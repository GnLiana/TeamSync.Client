using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamSync.Shared.Database;
using TeamSync.Shared.Models;

namespace TeamSync.Shared.Services
{
    public class MessageService
    {
        private readonly AppDbContext _context;

        public MessageService()
        {
            _context = new AppDbContext();
        }

        public void SaveMessage(Message message)
        {
            _context.Messages.Add(message);
            _context.SaveChanges();
        }

        public List<Message> GetChatHistory(int userId1, int userId2)
        {
            return _context.Messages
                .Where(m => (m.SenderId == userId1 && m.ReceiverId == userId2) ||
                           (m.SenderId == userId2 && m.ReceiverId == userId1))
                .OrderBy(m => m.Timestamp)
                .ToList();
        }

        public void MarkAsDelivered(int messageId)
        {
            var message = _context.Messages.Find(messageId);
            if (message != null)
            {
                message.IsDelivered = true;
                _context.SaveChanges();
            }
        }

        public void MarkAsRead(int messageId)
        {
            var message = _context.Messages.Find(messageId);
            if (message != null)
            {
                message.IsRead = true;
                _context.SaveChanges();
            }
        }
    }
}