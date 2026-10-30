# -*- coding: utf-8 -*-
path = r"C:\Lab\ProjetV3R\Projet-V3R\src\05_TESTS\EngagementCitoyen.Tests\AdminServicesTests.cs"
with open(path, "r", encoding="utf-8") as f:
    c = f.read()

test_code = """
    [Fact]
    public void TesterHashSqliteExistant()
    {
        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<EngagementCitoyen.Backend.Entities.Utilisateur>();
        var user = new EngagementCitoyen.Backend.Entities.Utilisateur { Identifiant = "gestionnaire@v3r.net", Role = "Gestionnaire" };
        var hash = "AQAAAAIAAYagAAAAEDI5XsPg1+LNhQeKXEdQQnqX5JhxefucEipJZHtOQDkFUprdTofI515FwFNqZfXDQA==";
        var res = hasher.VerifyHashedPassword(user, hash, "Admin123!");
        Assert.Equal(Microsoft.AspNetCore.Identity.PasswordVerificationResult.Success, res);
    }
}"""

c = c.rstrip()
if c.endswith("}"):
    c = c[:-1] + test_code

with open(path, "w", encoding="utf-8") as f:
    f.write(c)
print("Test added.")

