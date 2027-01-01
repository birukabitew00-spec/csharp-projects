using System;
using System.Collections;

namespace OrderPipeline
{
    class ValidationException : ApplicationException
    {
        public ValidationException(string message) : base(message) { }
        public ValidationException(string message, Exception inner) : base(message, inner) { }
    }

    class PaymentException : ApplicationException
    {
        public PaymentException(string message) : base(message) { }
        public PaymentException(string message, Exception inner) : base(message, inner) { }
    }

    class OrderProcessingException : ApplicationException
    {
        public OrderProcessingException(string message, Exception inner) : base(message, inner)
        {
            // Copy HelpLink and Data from the original exception
            HelpLink = inner.HelpLink;

            foreach (DictionaryEntry item in inner.Data)
            {
                Data.Add(item.Key, item.Value);
            }
        }
    }

    class OrderProcessor
    {
        public void ProcessOrder(string orderId, int quantity, decimal amount, decimal balance)
        {
            try
            {
                ValidateOrder(orderId, quantity);
                ChargePayment(orderId, amount, balance);
                ConfirmOrder(orderId);
            }
            catch (ValidationException ex)
            {
                Log(ex.Message);
                throw new OrderProcessingException("Order validation failed.", ex);
            }
            catch (PaymentException ex)
            {
                Log(ex.Message);
                throw new OrderProcessingException("Order payment failed.", ex);
            }
            catch (Exception ex)
            {
                Log(ex.Message);
                throw; // keeps the original stack trace
            }
            finally
            {
                Console.WriteLine("Cleaning up order " + orderId + ".");
            }
        }

        private void ValidateOrder(string orderId, int quantity)
        {
            if (quantity <= 0)
            {
                ValidationException ex = new ValidationException("Quantity must be more than zero.");
                ex.Data.Add("OrderId", orderId);
                ex.Data.Add("Quantity", quantity);
                ex.HelpLink = "https://example.com/help/validation";
                throw ex;
            }

            Console.WriteLine("Order is valid.");
        }

        private void ChargePayment(string orderId, decimal amount, decimal balance)
        {
            if (amount > balance)
            {
                PaymentException ex = new PaymentException("Not enough money.");
                ex.Data.Add("OrderId", orderId);
                ex.Data.Add("Amount", amount);
                ex.Data.Add("Balance", balance);
                ex.HelpLink = "https://example.com/help/payment";
                throw ex;
            }

            Console.WriteLine("Payment charged.");
        }

        private void ConfirmOrder(string orderId)
        {
            // Test case for the general catch block
            if (orderId == "ORD-004")
            {
                throw new InvalidOperationException("Confirmation service is down.");
            }

            Console.WriteLine("Order confirmed.");
        }

        private void Log(string msg)
        {
            Console.WriteLine("[LOG] " + msg);
        }
    }

    class Program
    {
        static void Main()
        {
            Test("ORD-001", 2, 500, 1000);   // success
            Test("ORD-002", 0, 500, 1000);   // validation error
            Test("ORD-003", 1, 1500, 1000);  // payment error
            Test("ORD-004", 1, 200, 1000);   // unexpected error
        }

        static void Test(string orderId, int quantity, decimal amount, decimal balance)
        {
            Console.WriteLine("\n----- " + orderId + " -----");
            OrderProcessor processor = new OrderProcessor();

            try
            {
                processor.ProcessOrder(orderId, quantity, amount, balance);
            }
            catch (OrderProcessingException ex)
            {
                Console.WriteLine("Message: " + ex.Message);
                Console.WriteLine("TargetSite: " + ex.TargetSite);
                Console.WriteLine("HelpLink: " + ex.HelpLink);

                foreach (DictionaryEntry item in ex.Data)
                {
                    Console.WriteLine(item.Key + ": " + item.Value);
                }

                Console.WriteLine("InnerException: " + ex.InnerException?.Message);
                Console.WriteLine("StackTrace: " + ex.StackTrace);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Message: " + ex.Message);
                Console.WriteLine("StackTrace: " + ex.StackTrace);
            }
        }
    }
}
