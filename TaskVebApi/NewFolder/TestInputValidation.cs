namespace TaskVebApi.NewFolder
{
    [TestFixture]
    public class TestInputValidation
    {
        [Test]
        public void InputSanitizer_RemovesSqlInjectionCharacters()
        {
            // Arrange
            string maliciousInput = "Robert'); DROP TABLE Users;--";
            string expectedSanitized = "Robert DROP TABLE Users--"; // Based on the sanitizer removing ', ), ;, and (

            // Act
            string sanitized = InputSanitizer.Sanitize(maliciousInput);

            // Assert
            Assert.AreEqual(expectedSanitized, sanitized);
        }

        [Test]
        public async Task DatabaseService_DoesNotAllowSqlInjection()
        {
            // Arrange
            string connectionString = "YourTestDbConnectionString"; // Use a test database!
            var dbService = new DatabaseService(connectionString);
            string maliciousInput = "Robert'); DROP TABLE Users;--";
            string email = "robert@example.com";

            // Act & Assert
            Assert.DoesNotThrowAsync(async () =>
            {
                await dbService.InsertUserAsync(maliciousInput, email);
            }, "SQL injection should not be possible with parameterized queries.");

            // Optionally, verify the Users table still exists and the user was inserted safely.
            // This requires additional setup and teardown for the test database.
        }
    }
}
using NUnit.Framework;

namespace TaskVebApi.NewFolder
{
    [TestFixture]
    public class TestInputValidation
    {
        // ...existing tests...

        [Test]
        public void InputSanitizer_RemovesScriptTags()
        {
            // Arrange
            string xssInput = "<script>alert('xss')</script>";

            // Act
            string sanitized = InputSanitizer.Sanitize(xssInput);

            // Assert
            Assert.False(sanitized.Contains("<script>"), "Sanitized value should not contain <script> tag.");
            Assert.False(sanitized.Contains("</script>"), "Sanitized value should not contain </script> tag.");
            Assert.False(sanitized.Contains("script", System.StringComparison.OrdinalIgnoreCase), "Sanitized value should not contain the word 'script'.");
        }
    }
}
