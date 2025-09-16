using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;
using RabbitMQ.Client;
using System.Text;
using TourFrontendBlazor.Services;

namespace TourFrontendBlazor.Components.Pages
{
    public partial class BookingForm : ComponentBase
    {
        private BookingFormModel bookingForm = new();
        private bool isSubmitting = false;
        private string statusMessage = string.Empty;
        private string alertClass = string.Empty;

        [Inject]
        public required RabbitService Rabbit { get; set; }


        private async Task HandleSubmit()
        {
            isSubmitting = true;

            try
            {
                // RabbitMQ kode her
                if (bookingForm.Action == "Book")
                {
                    makeBooking();
                }
                else if (bookingForm.Action == "Cancel")
                {
                    cancelBooking();
                }

                    // Simuler en kort delay
                    await Task.Delay(1000);

                statusMessage = $"Form submitted successfully! Action: {bookingForm.Action}, Tour: {bookingForm.Tour}";
                alertClass = "alert-success";

                // Reset form efter success
                bookingForm = new BookingFormModel();
            }
            catch (Exception ex)
            {
                statusMessage = $"Error: {ex.Message}";
                alertClass = "alert-danger";
            }
            finally
            {
                isSubmitting = false;
            }
        }

        private void ClearMessage()
        {
            statusMessage = string.Empty;
        }

        private async Task makeBooking()
        {
            await Rabbit.PublishToQueue("tour.booked", bookingForm);
        }

        private async Task cancelBooking()
        {
            await Rabbit.PublishToQueue("tour.cancelled", bookingForm);
        }
    }

    public class BookingFormModel
    {
        [Required(ErrorMessage = "Navn er påkrævet")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email er påkrævet")]
        [EmailAddress(ErrorMessage = "Ugyldig email adresse")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tour skal vælges")]
        public string Tour { get; set; } = string.Empty;

        [Required(ErrorMessage = "Handling skal vælges")]
        public string Action { get; set; } = string.Empty;
    }

    public class ComponentEnums
    {
        public enum Actions { Book, Cancel }
    }
}