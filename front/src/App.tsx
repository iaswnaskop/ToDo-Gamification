import { useState } from "react";
import "./App.css";
import LoginPage from "./LoginPage";
import ScorePage from "./ScorePage";

function App() {
  const [isLoggedIn, setLoggedIn] = useState(false);

  const handleLogout = () => {
    setLoggedIn(false);
  };
  return (
    <div className="min-h-screen flex items-center justify-center bg-gradient-to-r from-blue-600 to-emerald-400">
      {!isLoggedIn ? (
        <LoginPage onLogin={() => setLoggedIn(true)}></LoginPage>
      ) : (
        <ScorePage onLogout={handleLogout}></ScorePage>
      )}
    </div>
  );
}

export default App;
