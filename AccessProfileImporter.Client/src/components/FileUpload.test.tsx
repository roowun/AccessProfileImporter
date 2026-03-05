import { render, screen } from '@testing-library/react';
import { describe, it, expect } from 'vitest';
import FileUpload from './FileUpload';

describe('FileUpload', () => {
  it('renders the upload component', () => {
    render(<FileUpload />);
    expect(screen.getByText(/Upload Excel File/i)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /Upload/i })).toBeInTheDocument();
  });
});
