import { render, screen } from '@testing-library/react';
import { describe, it, expect, vi } from 'vitest';
import DownloadDashboard from './DownloadDashboard';

describe('DownloadDashboard', () => {
  it('renders the download dashboard', () => {
    render(<DownloadDashboard />);
    expect(screen.getByText(/Dashboard & Export/i)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /Download Current Profiles/i })).toBeInTheDocument();
  });
});
