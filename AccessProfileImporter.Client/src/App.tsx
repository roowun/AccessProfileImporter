import './App.css'
import FileUpload from './components/FileUpload'
import DownloadDashboard from './components/DownloadDashboard'

function App() {
  return (
    <div className="App">
      <header className="App-header">
        <h1>Access Profile Importer</h1>
      </header>
      <main className="container">
        <FileUpload />
        <DownloadDashboard />
      </main>
    </div>
  )
}

export default App
