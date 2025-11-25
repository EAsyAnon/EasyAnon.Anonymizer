# Contributing to EasyAnon.Anonymizer

Thank you for your interest in contributing to EasyAnon.Anonymizer! We welcome contributions from the community.

## Code of Conduct

This project adheres to a [Code of Conduct](CODE_OF_CONDUCT.md). By participating, you are expected to uphold this code. Please read it before contributing.

## Security

If you discover a security vulnerability, please **do not** open a public issue. Instead, please report it privately following our [Security Policy](SECURITY.md).

## Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- Git
- A code editor (Visual Studio, VS Code, or Rider)

### Development Setup

1. **Fork the repository**
   ```bash
   # Click the "Fork" button on GitHub
   ```

2. **Clone your fork**
   ```bash
   git clone https://github.com/your-username/EasyAnon.Anonymizer.git
   cd EasyAnon.Anonymizer
   ```

3. **Create a feature branch**
   ```bash
   git checkout -b feature/my-new-feature
   ```

4. **Install dependencies**
   ```bash
   dotnet restore
   ```

5. **Build the solution**
   ```bash
   dotnet build
   ```

6. **Run tests**
   ```bash
   dotnet test
   ```

## Making Changes

### Coding Standards

- Follow the [SOFTWARE_DEVELOPMENT_BEST_PRACTICES.md](SOFTWARE_DEVELOPMENT_BEST_PRACTICES.md)
- Use C# 12 features where appropriate
- Enable nullable reference types
- Use XML documentation for all public APIs
- Keep methods small and focused (< 20 lines ideally)
- Follow SOLID principles

### Code Style

- Use PascalCase for classes, methods, and properties
- Use _camelCase for private fields
- Use camelCase for local variables and parameters
- Add license header to all new files
- Maintain consistent indentation (4 spaces)

### Testing Requirements

- Write unit tests for all new features
- Aim for 80%+ code coverage
- Use xUnit for test framework
- Use Moq for mocking
- Use FluentAssertions for assertions
- Follow AAA pattern (Arrange, Act, Assert)

### Commit Message Format

We use [Conventional Commits](https://www.conventionalcommits.org/):

- `feat:` New feature (e.g., `feat: add SVS format support`)
- `fix:` Bug fix (e.g., `fix: handle null reference in format detector`)
- `docs:` Documentation changes (e.g., `docs: update README with new examples`)
- `test:` Adding or updating tests (e.g., `test: add unit tests for DICOM handler`)
- `refactor:` Code refactoring (e.g., `refactor: extract validation logic`)
- `perf:` Performance improvements (e.g., `perf: optimize large file processing`)
- `chore:` Maintenance tasks (e.g., `chore: update dependencies`)

Examples:
```bash
git commit -m "feat: add NDPI format support"
git commit -m "fix: correct patient ID anonymization"
git commit -m "docs: add troubleshooting guide"
```

## Pull Request Process

1. **Update your branch**
   ```bash
   git fetch upstream
   git rebase upstream/main
   ```

2. **Run all tests**
   ```bash
   dotnet test
   ```

3. **Ensure no warnings**
   ```bash
   dotnet build --configuration Release
   ```

4. **Update documentation**
   - Update README.md if needed
   - Update CHANGELOG.md
   - Add XML documentation to new public APIs

5. **Push your changes**
   ```bash
   git push origin feature/my-new-feature
   ```

6. **Create a Pull Request**
   - Go to GitHub and create a PR from your fork
   - Fill out the PR template completely
   - Link related issues
   - Wait for review

### Pull Request Guidelines

- Keep PRs focused on a single feature or fix
- Include tests for new functionality
- Update documentation as needed
- Ensure all CI checks pass
- Respond to review feedback promptly
- Be respectful and constructive

## Areas for Contribution

We welcome contributions in the following areas:

### High Priority
- 🔴 **SVS Format Support** - Implement SvsFormatHandler
- 🔴 **NDPI Format Support** - Implement NdpiFormatHandler
- 🔴 **MRXS Format Support** - Implement MrxsFormatHandler
- 🔴 **Batch Processing** - Support processing multiple files
- 🔴 **Integration Tests** - Comprehensive end-to-end tests

### Medium Priority
- 🟡 **Performance Optimization** - Optimize large file processing
- 🟡 **Additional Anonymization Strategies** - Implement more strategies
- 🟡 **Configuration UI** - Interactive configuration tool
- 🟡 **Progress Reporting** - Real-time progress for large files
- 🟡 **Validation Enhancements** - More comprehensive file validation

### Low Priority
- 🟢 **Documentation** - Improve and expand documentation
- 🟢 **Examples** - Add more usage examples
- 🟢 **Code Quality** - Refactoring and improvements
- 🟢 **Translations** - Localize error messages

## Reporting Issues

### Bug Reports

Use the bug report template and include:
- Clear description of the problem
- Steps to reproduce
- Expected vs actual behavior
- Environment details (OS, .NET version, file format)
- Log files (if available)

### Feature Requests

Use the feature request template and include:
- Problem description
- Proposed solution
- Alternative approaches considered
- Whether you're willing to implement it

## Questions?

- 📖 Check the [documentation](docs/)
- 💬 Start a [GitHub Discussion](https://github.com/[YOUR-ORG]/EasyAnon.Anonymizer/discussions)
- 🐛 Open an [issue](https://github.com/[YOUR-ORG]/EasyAnon.Anonymizer/issues)

## Recognition

Contributors will be recognized in:
- [CONTRIBUTORS.md](CONTRIBUTORS.md) file
- Release notes
- Project README
- Security advisories (for security contributions)

## License

By contributing, you agree that your contributions will be licensed under the MIT License.

---

Thank you for contributing to EasyAnon.Anonymizer! 🎉

