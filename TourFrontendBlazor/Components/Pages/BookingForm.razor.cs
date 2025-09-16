using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;

namespace TourFrontendBlazor.Components.Pages
{
    public partial class BookingForm : ComponentBase
    {
        private BookingFormModel bookingForm = new();
        private bool isSubmitting = false;
        private string statusMessage = string.Empty;
        private string alertClass = string.Empty;

        private async Task HandleSubmit()
        {
            isSubmitting = true;

            try
            {
                // Indsæt RabbitMQ kode her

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