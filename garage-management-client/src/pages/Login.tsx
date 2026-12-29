import { useState, type SubmitEvent } from "react"
import { getRoles } from "../utils/auth"
import { useNavigate } from "react-router-dom"
import './Login.css'

function Login() {
  const [email, setEmail] = useState("")
  const [emailError, setEmailError] = useState("")
  const [password, setPassword] = useState("")
  const [passwordError, setPasswordError] = useState("")
  const [error, setError] = useState("")

  const navigate = useNavigate()

  const handleLogin = async (e: SubmitEvent<HTMLFormElement>) => {
    e.preventDefault()
    setError("")
    setEmailError("")
    setPasswordError("")

    if(!email.trim())
    {
      setEmailError("Please enter your email")
      return
    }

    if(!password)
    {
      setPasswordError("Please enter your password")
      return
    }

    try 
    {
      const response = await fetch(`/api/auth/login`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json"
        },
        body: JSON.stringify({
          email: email.trim(),
          password
        })
      })

      if(!response.ok)
      {
        setError("Invalid email or password.")
        return
      }

      const data: { token: string } = await response.json()

      if (!data.token) {
        setError("Invalid login response.")
        return
      }

      localStorage.setItem("token", data.token)

      const roles = getRoles()

      if (roles.includes("Admin") || roles.includes("Staff")) {
        navigate("/customers")
      } else if (roles.includes("Mechanic")) {
        navigate("/mechanictasks")
      } else {
        localStorage.removeItem("token")
        setError("Your account does not have an authorised role.")
      }
    }
    catch 
    {
      setError("Unable to connect to server.")
    }
  }
  return (
    <main className="auth-page">
      <div className="auth-card">
        <h1>Login</h1>
          {error && (
            <p className="validation-error">
              {error}
            </p>
          )}

        <form className="auth-form" onSubmit={handleLogin}>
        <div className="auth-form-group">
          {emailError && (
          <p className="validation-error">{emailError}</p>
          )}
          <label htmlFor="email">Email</label>
          <input
          id="email"
          type="email"
          value={email}
          onChange={event => {
            setEmail(event.target.value)
            setEmailError("")
            setError("")
          }}
          />
        </div>

        <div className="auth-form-group">
          {passwordError && (
          <p className="validation-error">{passwordError}</p>
          )}
          <label htmlFor="password">Password</label>
          <input
          id="password"
          type="password"
          value={password}
          onChange={event => {
            setPassword(event.target.value)
            setPasswordError("")
            setError("")
          }}
          />
        </div>

        <button className="auth-button" type="submit">
          Login
        </button>
      </form>
      </div>
    </main>
  )
}

export default Login