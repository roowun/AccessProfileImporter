import React, { useState } from 'react';

const DownloadDashboard: React.FC = () => {
  const [isDownloading, setIsDownloading] = useState<boolean>(false);
  const [error, setError] = useState<string>('');

  const handleDownload = async () => {
    setIsDownloading(true);
    setError('');

    try {
      const response = await fetch('/api/profiles/download');
      
      if (response.ok) {
        const blob = await response.blob();
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = 'Profiles.xlsx';
        document.body.appendChild(a);
        a.click();
        a.remove();
        window.URL.revokeObjectURL(url);
      } else {
        const errorText = await response.text();
        setError(`Download failed: ${errorText}`);
      }
    } catch (err) {
      setError(`Error: ${err instanceof Error ? err.message : 'Unknown error'}`);
    } finally {
      setIsDownloading(false);
    }
  };

  return (
    <div style={{ padding: '20px', border: '1px solid #ccc', borderRadius: '8px' }}>
      <h3>Dashboard & Export</h3>
      <p>Download the current set of profiles as an Excel file.</p>
      <div style={{ marginBottom: '10px' }}>
        <button 
          onClick={handleDownload} 
          disabled={isDownloading}
          style={{ 
            padding: '10px 20px', 
            backgroundColor: '#28a745', 
            color: 'white', 
            border: 'none', 
            borderRadius: '4px',
            cursor: isDownloading ? 'not-allowed' : 'pointer',
            fontSize: '16px'
          }}
        >
          {isDownloading ? 'Preparing Download...' : 'Download Current Profiles'}
        </button>
      </div>
      {error && (
        <div style={{ 
          marginTop: '15px', 
          padding: '10px', 
          borderRadius: '4px',
          backgroundColor: '#f8d7da',
          color: '#721c24',
          border: '1px solid #f5c6cb'
        }}>
          {error}
        </div>
      )}
    </div>
  );
};

export default DownloadDashboard;
