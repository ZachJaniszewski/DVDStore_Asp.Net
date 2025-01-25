using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.BL.Models;
using ZJJ.DVDCentral.PL;
using ZJJ.DVDCentral.PL.Entities;

namespace ZJJ.DVDCentral.BL
{

    public class LoginFailureException : Exception
    {
        public LoginFailureException() : base("Cannot log in with these credentials.  Your IP Address has been saved.")
        {

        }
        public LoginFailureException(string message) : base(message)
        {

        }

    }
    public class UserManager
    {

        public static string GetHash(string password)
        {
            using (var hasher = SHA1.Create())
            {
                var hashbytes = Encoding.UTF8.GetBytes(password);
                return Convert.ToBase64String(hasher.ComputeHash(hashbytes));
            }
        }


        public static User LoadById(int id)
        {
            try
            {
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    var tblUser = dc.tblUsers.FirstOrDefault(u => u.Id == id);
                    if (tblUser != null)
                    {
                        return new User
                        {
                            Id = tblUser.Id,
                            UserId = tblUser.UserId,
                            FirstName = tblUser.FirstName,
                            LastName = tblUser.LastName,  
                        };
                    }
                    else
                    {
                        throw new Exception("User not found.");
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<User> Load()
        {
            try
            {
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    var users = dc.tblUsers.Select(u => new User
                    {
                        Id = u.Id,
                        UserId = u.UserId,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                    }).ToList();

                    return users;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int Update(User user, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    var entity = dc.tblUsers.FirstOrDefault(u => u.Id == user.Id);
                    if (entity != null)
                    {
                        entity.UserId= user.UserId;
                        entity.FirstName = user.FirstName;
                        entity.LastName = user.LastName;
                        entity.Password = GetHash(user.Password); 

                        results = dc.SaveChanges();
                        if (rollback) transaction.Rollback();
                    }
                    else
                    {
                        throw new Exception("User not found.");
                    }
                }
                return results;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static void HashExistingPasswords()
        {
            using (DVDCentralEntities dc = new DVDCentralEntities())
            {
                var users = dc.tblUsers.ToList();
                foreach (var user in users)
                {
                    user.Password = GetHash(user.Password); 
                }
                dc.SaveChanges();
            }
        }



        public static int DeleteAll()
            {
                try
                {
                    using (DVDCentralEntities dc = new DVDCentralEntities())
                    {
                        dc.tblUsers.RemoveRange(dc.tblUsers.ToList());
                        return dc.SaveChanges();
                    }
                }
                catch (Exception)
                {

                    throw;
                }
            }

            public static int Insert(User user, bool rollback = false)
            {
                try
                {
                    int results = 0;
                    using (DVDCentralEntities dc = new DVDCentralEntities())
                    {
                        IDbContextTransaction transaction = null;
                        if (rollback) transaction = dc.Database.BeginTransaction();

                        tblUser entity = new tblUser();

                        entity.Id = dc.tblUsers.Any() ? dc.tblUsers.Max(s => s.Id) + 1 : 1;
                        entity.UserId = user.UserId;
                        entity.FirstName = user.FirstName;
                        entity.LastName = user.LastName;
                        entity.Password = GetHash(user.Password);

                        // IMPORTANT - BACK FILL THE ID
                        user.Id = entity.Id;

                        dc.tblUsers.Add(entity);
                        results = dc.SaveChanges();

                        if (rollback) transaction.Rollback();

                    }

                    return results;
                }
                catch (Exception)
                {

                    throw;
                }
            }

        public static bool Login(User user)
        {
            try
            {
                if (!string.IsNullOrEmpty(user.UserId))
                {
                    if (!string.IsNullOrEmpty(user.Password))
                    {
                        using (DVDCentralEntities dc = new DVDCentralEntities())
                        {
                            tblUser tblUser = dc.tblUsers.FirstOrDefault(u => u.UserId == user.UserId);
                            if (tblUser != null)
                            {
                                if (tblUser.Password == GetHash(user.Password))
                                {
                                    // Login successful
                                    user.Id = tblUser.Id;
                                    user.FirstName = tblUser.FirstName;
                                    user.LastName = tblUser.LastName;
                                    return true;
                                }
                                else
                                {
                                    throw new LoginFailureException();
                                }
                            }
                            else
                            {
                                throw new LoginFailureException("UserId was not found.");
                            }
                        }
                    }
                    else
                    {
                        throw new LoginFailureException("Password was not set.");
                    }
                }
                else
                {
                    throw new LoginFailureException("UserId was not set.");
                }
            }
            catch (LoginFailureException)
            {
                throw;
            }
            catch (Exception)
            {

                throw;
            }
        }



        public static void Seed()
            {
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {

                    if (!dc.tblUsers.Any())
                    {
                        User user = new User
                        {
                            UserId = "zjames",
                            FirstName = "Zach",
                            LastName = "Janiszewski",
                            Password = "GoBucks"
                        };
                        Insert(user);

                        user = new User
                        {
                            UserId = "bfoote",
                            FirstName = "Brian",
                            LastName = "Foote",
                            Password = "maple"
                        };
                        Insert(user);
                    }
                }
            }
        }
    }



