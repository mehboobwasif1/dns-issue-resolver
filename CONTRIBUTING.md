# Contributing to DNS Issue Resolver

Thank you for your interest in contributing to DNS Issue Resolver! This document provides guidelines for contributing to the project.

## Getting Started

1. Fork the repository
2. Clone your fork locally
3. Create a new branch for your feature or fix
4. Make your changes
5. Commit with descriptive messages
6. Push to your fork
7. Submit a pull request

## Development Setup

### Requirements

- Visual Studio 2022 or Visual Studio Code
- .NET 6.0 SDK or later
- Windows 10 or later (for development)

### Building from Source

```bash
git clone https://github.com/mehboobwasif1/dns-issue-resolver.git
cd dns-issue-resolver
dotnet build
dotnet run
```

## Code Style Guidelines

- Follow Microsoft's C# coding conventions
- Use meaningful variable and method names
- Add XML documentation comments for public members
- Keep methods focused and reasonably sized
- Use async/await for I/O operations

## Commit Messages

Use clear and descriptive commit messages:

```
Add DNS validation service
Fix timeout issue in resolver
Update documentation for new features
```

## Pull Request Process

1. Update the README.md with any new features or changes
2. Update CHANGELOG.md with notable changes
3. Ensure your code follows the style guidelines
4. Write clear commit messages
5. Provide a detailed description of your changes in the PR

## Types of Contributions

### Bug Reports

When reporting bugs, please include:

- Clear description of the issue
- Steps to reproduce
- Expected behavior vs. actual behavior
- System information (OS, .NET version, etc.)
- Screenshots if applicable

### Feature Requests

For feature requests, please include:

- Clear description of the desired feature
- Use case and benefits
- Possible implementation approach
- Any related issues

### Code Contributions

- Ensure all tests pass
- Add tests for new functionality
- Update documentation
- Follow the existing code style

## Testing

Before submitting your pull request:

```bash
dotnet build
dotnet test (when tests are added)
```

## Questions?

Feel free to open an issue for any questions or discussions about the project.

## License

By contributing to DNS Issue Resolver, you agree that your contributions will be licensed under its MIT License.

---

Thank you for contributing to DNS Issue Resolver!
