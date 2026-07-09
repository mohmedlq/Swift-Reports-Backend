using Business;
using DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Swift_Reports.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllCustomers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<CustomerDTO>> GetAllCustomers()
        {
            var customers = CustomerBusiness.GetAllCustomers();
            if (customers == null || customers.Count == 0)
                return NotFound("لا يوجد عملاء في النظام.");

            return Ok(customers);
        }

        [HttpGet("{customerId}", Name = "GetCustomerById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<CustomerDTO> GetCustomerById(int customerId)
        {
            var customer = CustomerBusiness.Find(customerId);
            if (customer == null)
                return NotFound($"العميل رقم {customerId} غير موجود.");

            return Ok(customer.CustomerDTO);
        }

        [HttpGet("Search/{keyword}", Name = "SearchCustomers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<CustomerDTO>> SearchCustomers(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest("يجب إدخال كلمة بحث صحيحة.");

            var customers = CustomerBusiness.SearchCustomers(keyword);
            if (customers == null || customers.Count == 0)
                return NotFound($"لم يتم العثور على أي عميل يطابق كلمة البحث: {keyword}");

            return Ok(customers);
        }

        [HttpPost("Add", Name = "AddCustomer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<CustomerDTO> AddCustomer([FromBody] CustomerDTO newCustomerDto)
        {
            if (newCustomerDto == null || string.IsNullOrWhiteSpace(newCustomerDto.FirstName))
                return BadRequest("بيانات العميل غير صالحة أو الاسم الأول مفقود.");

            CustomerBusiness customer = new CustomerBusiness();
            customer.FirstName = newCustomerDto.FirstName;
            customer.LastName = newCustomerDto.LastName;
            customer.Email = newCustomerDto.Email;
            customer.Phone = newCustomerDto.Phone;

            if (customer.Save())
            {
                return CreatedAtRoute("GetCustomerById", new { customerId = customer.CustomerID }, customer.CustomerDTO);
            }

            return BadRequest("حدث خطأ أثناء حفظ العميل.");
        }

        [HttpPut("Update/{customerId}", Name = "UpdateCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<CustomerDTO> UpdateCustomer(int customerId, [FromBody] CustomerDTO updatedCustomerDto)
        {
            if (updatedCustomerDto == null || customerId != updatedCustomerDto.CustomerID)
                return BadRequest("بيانات العميل غير متطابقة أو غير صالحة.");

            var customer = CustomerBusiness.Find(customerId);
            if (customer == null)
                return NotFound($"العميل رقم {customerId} غير موجود.");

            customer.FirstName = updatedCustomerDto.FirstName;
            customer.LastName = updatedCustomerDto.LastName;
            customer.Email = updatedCustomerDto.Email;
            customer.Phone = updatedCustomerDto.Phone;

            if (customer.Save())
            {
                return Ok(customer.CustomerDTO);
            }

            return BadRequest("حدث خطأ أثناء تحديث بيانات العميل.");
        }

        [HttpDelete("Delete/{customerId}", Name = "DeleteCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteCustomer(int customerId)
        {
            var customer = CustomerBusiness.Find(customerId);
            if (customer == null)
                return NotFound($"العميل رقم {customerId} غير موجود أصلاً.");

            if (CustomerBusiness.Delete(customerId))
            {
                return Ok($"تم حذف العميل رقم {customerId} بنجاح.");
            }

            return BadRequest("حدث خطأ أثناء محاولة حذف العميل (قد يكون مرتبطاً بتقارير موجودة).");
        }
    }
}