with open('Projet-V3R/src/05_TESTS/EngagementCitoyen.Tests/AdminCrudTests.cs', 'r', encoding='utf-8') as f:
    c = f.read()

c = c.replace('using EngagementCitoyen.Backend.Entities;\n', 'using EngagementCitoyen.Backend.Entities;\nusing Inscription = EngagementCitoyen.Backend.Entities.Inscription;\n')

with open('Projet-V3R/src/05_TESTS/EngagementCitoyen.Tests/AdminCrudTests.cs', 'w', encoding='utf-8') as f:
    f.write(c)

print("Aliased Inscription in AdminCrudTests.cs")

