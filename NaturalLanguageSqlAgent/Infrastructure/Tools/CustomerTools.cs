using Microsoft.EntityFrameworkCore;
using NaturalLanguageSqlAgent.Infrastructure.Persistence;

namespace NaturalLanguageSqlAgent.Infrastructure.Tools;

public class CustomerTools
{
    private readonly AppDbContext _context;

    public CustomerTools(AppDbContext context)
    {
        _context = context;
    }

    // get customer by ID
    public async Task<object> GetCustomerById(
        int id,
        CancellationToken token = default)
    {
        var customer = await _context.Customers
            .AsNoTracking()
            .SingleOrDefaultAsync(c => c.Id == id, token);

        if (customer is null)
        {
            return new
            {
                found = false,
                message = "Customer not found."
            };
        }

        return new
        {
            found = true,
            customer = new
            {
                customer.Id,
                customer.FirstName,
                customer.LastName,
                customer.PhoneNumber,
                customer.Email
            }
        };
    }


    // get customer by first name and last name
    public async Task<object> GetCustomerByName(
        string firstName,
        string lastName,
        CancellationToken token = default)
    {
        var customer = await _context.Customers
            .AsNoTracking()
            .SingleOrDefaultAsync(
                c => c.FirstName == firstName &&
                     c.LastName == lastName,
                token);

        if (customer is null)
        {
            return new
            {
                found = false,
                message = "Customer not found."
            };
        }

        return new
        {
            found = true,
            customer = new
            {
                customer.Id,
                customer.FirstName,
                customer.LastName,
                customer.PhoneNumber,
                customer.Email
            }
        };
    }


    // get all customers
    public async Task<object> GetCustomers(
        CancellationToken token = default)
    {
        var customers = await _context.Customers
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .Select(c => new
            {
                c.Id,
                c.FirstName,
                c.LastName,
                c.PhoneNumber,
                c.Email
            })
            .ToListAsync(token);

        return new
        {
            count = customers.Count,
            customers
        };
    }


    // create customer
    public async Task<object> CreateCustomer(
        string firstName,
        string lastName,
        string phoneNumber,
        string email,
        CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(phoneNumber))
        {
            return new
            {
                success = false,
                message = "First name, last name and phone number are required."
            };
        }

        var exists = await _context.Customers
            .AnyAsync(
                c => c.FirstName == firstName &&
                     c.LastName == lastName,
                token);

        if (exists)
        {
            return new
            {
                success = false,
                message = "A customer with this name already exists."
            };
        }

        var customer = new Domain.Models.Customer
        {
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            PhoneNumber = phoneNumber.Trim(),
            Email = email.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Customers.Add(customer);

        await _context.SaveChangesAsync(token);

        return new
        {
            success = true,
            customer = new
            {
                customer.Id,
                customer.FirstName,
                customer.LastName,
                customer.PhoneNumber,
                customer.Email
            }
        };
    }


    // update customer
    public async Task<object> UpdateCustomer(
        int id,
        string? phoneNumber = null,
        string? email = null,
        CancellationToken token = default)
    {
        var customer = await _context.Customers
            .SingleOrDefaultAsync(c => c.Id == id, token);

        if (customer is null)
        {
            return new
            {
                success = false,
                message = "Customer not found."
            };
        }

        if (phoneNumber is not null)
        {
            customer.PhoneNumber = phoneNumber.Trim();
        }

        if (email is not null)
        {
            customer.Email = email.Trim();
        }

        await _context.SaveChangesAsync(token);

        return new
        {
            success = true,
            customer = new
            {
                customer.Id,
                customer.FirstName,
                customer.LastName,
                customer.PhoneNumber,
                customer.Email
            }
        };
    }


    // delete customer
    public async Task<object> DeleteCustomer(
        int id,
        CancellationToken token = default)
    {
        var customer = await _context.Customers
            .SingleOrDefaultAsync(c => c.Id == id, token);

        if (customer is null)
        {
            return new
            {
                success = false,
                message = "Customer not found."
            };
        }

        _context.Customers.Remove(customer);

        await _context.SaveChangesAsync(token);

        return new
        {
            success = true,
            message = $"Customer {id} deleted."
        };
    }


    // get customer orders
    public async Task<object> GetCustomerOrders(
        int customerId,
        CancellationToken token = default)
    {
        var customerExists = await _context.Customers
            .AnyAsync(c => c.Id == customerId, token);

        if (!customerExists)
        {
            return new
            {
                found = false,
                message = "Customer not found."
            };
        }

        var orders = await _context.Orders
            .AsNoTracking()
            .Where(o => o.CustomerId == customerId)
            .OrderBy(o => o.Id)
            .Select(o => new
            {
                o.Id,
                o.ProductName,
                o.Amount,
                o.CreatedAt
            })
            .ToListAsync(token);

        return new
        {
            found = true,
            orders
        };
    }
}