# Product Guidelines: AccessProfileImporter

## Prose Style
- **Clear and Technical:** Communication should be concise, professional, and technical where appropriate for its developer audience.
- **Action-Oriented:** Use active verbs for UI labels (e.g., "Upload File," "Download Report") and error messages.
- **Consistent Terminology:** Consistently use "Profile" and "DTO" as defined in the technical specification.

## Branding & Visual Style
- **Standard Business UI:** A clean, neutral color palette (blues, greys, and white) that emphasizes readability and focus on data.
- **Typography:** Use sans-serif fonts (e.g., Segoe UI, Roboto) for a modern, professional look.
- **Grid-Based Layout:** Align elements to a consistent grid for a structured, dashboard-like experience.

## UX Principles
- **Efficiency First:** Minimize clicks for frequent tasks like uploading and downloading files.
- **Informative Feedback:** Provide clear, real-time status updates (e.g., "Processing file...", "File uploaded successfully") and detailed error messages if data validation fails.
- **Confirmation before Action:** Ask for confirmation before major data operations if they are destructive or non-trivial.
- **Responsive Design:** Ensure the application is usable on various screen sizes, focusing on desktop and tablet views for technical work.

## Data Handling & Validation
- **Immediate Validation:** Validate uploaded files as soon as possible and provide a detailed report of any errors (e.g., "Row 5: ProfileId is required").
- **Graceful Error Handling:** Ensure the application remains stable even when encountering malformed data or unexpected inputs.
