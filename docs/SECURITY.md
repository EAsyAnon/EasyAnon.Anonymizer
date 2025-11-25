# Security Policy

## Supported Versions

We actively support the following versions of EasyAnon.Anonymizer with security updates:

| Version | Supported          |
| ------- | ------------------ |
| 1.x.x   | :white_check_mark: |
| < 1.0   | :x:                |

## Reporting a Vulnerability

**We take security vulnerabilities seriously.** Given that this software handles medical imaging data and performs anonymization, security issues could have serious implications for patient privacy and data protection.

### How to Report

Please report security vulnerabilities **privately** using one of the following methods:

1. **Email**: [INSERT SECURITY EMAIL - e.g., security@yourdomain.com]
2. **GitHub Security Advisory**: Use the "Report a vulnerability" button on the repository's Security tab
3. **Private Issue**: Create a private security advisory through GitHub

**DO NOT** create a public GitHub issue for security vulnerabilities.

### What to Include

When reporting a vulnerability, please provide:

- **Description**: Clear description of the vulnerability
- **Impact**: Potential impact on data privacy, security, or functionality
- **Steps to Reproduce**: Detailed steps to reproduce the issue
- **Affected Versions**: Which versions are affected
- **Suggested Fix**: If you have ideas for a fix (optional)
- **Proof of Concept**: If applicable, a minimal example demonstrating the issue

### Response Timeline

- **Initial Response**: Within 48 hours
- **Status Update**: Within 7 days
- **Resolution**: Depends on severity, but we aim for:
  - **Critical**: 7 days
  - **High**: 30 days
  - **Medium**: 90 days
  - **Low**: Next release cycle

### Disclosure Policy

We follow a **coordinated disclosure** process:

1. Reporter submits vulnerability privately
2. We acknowledge receipt within 48 hours
3. We investigate and confirm the vulnerability
4. We develop and test a fix
5. We release the fix in a security update
6. We publicly disclose the vulnerability (after fix is available)

We will credit you in the security advisory unless you prefer to remain anonymous.

## Security Best Practices

### For Users

- **Always verify anonymization results** before sharing files
- **Use the latest version** of the software
- **Keep your system updated** with security patches
- **Review logs** for any suspicious activity
- **Follow HIPAA/GDPR guidelines** for handling medical data
- **Never process real patient data** in development/testing environments

### For Developers

- **Never commit real patient data** or PHI to the repository
- **Use synthetic test data** for development and testing
- **Review code changes** for potential security issues
- **Follow secure coding practices** (input validation, output sanitization)
- **Keep dependencies updated** to avoid known vulnerabilities
- **Use dependency scanning tools** to identify vulnerable packages

## Known Security Considerations

### Medical Data Handling

- This software processes DICOM files which may contain Protected Health Information (PHI)
- Always ensure proper access controls on input/output directories
- Verify anonymization completeness before sharing files
- Consider additional validation tools for compliance requirements

### Dependencies

We regularly update dependencies to address security vulnerabilities. Known issues are tracked in:
- GitHub Security Advisories
- Dependabot alerts
- Project issue tracker

### Reporting False Positives

If you believe a security tool has flagged a false positive, please:
1. Verify it's actually a false positive
2. Report it through normal channels (not security email)
3. Provide evidence and context

## Security Acknowledgments

We thank security researchers and community members who responsibly report vulnerabilities. Contributors will be recognized in:
- Security advisories
- Release notes
- CONTRIBUTORS.md file

## Additional Resources

- [OWASP Medical Device Security](https://owasp.org/www-project-medical-device-security/)
- [HIPAA Security Rule](https://www.hhs.gov/hipaa/for-professionals/security/index.html)
- [GDPR Data Protection](https://gdpr.eu/)
- [DICOM Security](https://www.dicomstandard.org/current/)

---

**Remember**: This software is provided "as-is" for research and educational purposes. Always verify anonymization results and ensure compliance with applicable regulations before using in production environments.

