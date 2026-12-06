using Microsoft.EntityFrameworkCore;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Data;

namespace Uniaraxa.Infra.Repositories
{
    // Persistência em banco de dados via Entity Framework Core.
    public class TeacherRepository : ITeacherRepository
    {
        private readonly AppDbContext _context;

        public TeacherRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddTeacher(Teacher teacher)
        {
            _context.Teachers.Add(teacher);
            _context.SaveChanges();
        }

        public void UpdateTeacher(Teacher teacher)
        {
            var existing = _context.Teachers.Find(teacher.Id);
            if (existing is null) return;

            existing.Name = teacher.Name;
            existing.Email = teacher.Email;
            existing.UrlLattes = teacher.UrlLattes;
            existing.DataAdmissao = teacher.DataAdmissao;

            _context.SaveChanges();
        }

        public void DeleteTeacher(int id)
        {
            var existing = _context.Teachers.Find(id);
            if (existing is null) return;

            _context.Teachers.Remove(existing);
            _context.SaveChanges();
        }

        public List<Teacher> GetAllTeachers()
        {
            return _context.Teachers.AsNoTracking().ToList();
        }

        public Teacher? GetTeacherById(int id)
        {
            return _context.Teachers.AsNoTracking().FirstOrDefault(t => t.Id == id);
        }
    }
}
