import './App.css'
import FileUpload from './components/FileUpload'
import DownloadDashboard from './components/DownloadDashboard'

function App() {
  return (
    <div className="App">
      <header className="App-header">
        <h1>Access Profile Importer</h1>
        <p className="description">
          A tool for bulk importing and exporting access profiles using Excel files.
        </p>
      </header>
      <main className="container">
        <FileUpload />
        <DownloadDashboard />
        <div className="help-section">
          <h3>How to use:</h3>
          <ol>
            <li>Prepare an Excel (.xlsx) file with columns: <strong>Id, Name, Description, ProfileId</strong>.</li>
            <li>Click 'Choose File' and select your file.</li>
            <li>Click 'Upload' to import the data into the database.</li>
            <li>Use the 'Download' button below to export all current profiles back to Excel.</li>
          </ol>
        </div>
      </main>
    </div>
  )
}

export default App
