import { useState} from "react"
import { useNavigate } from "react-router-dom"
import './AddCustomer.css'

function AddCustomer() {

  const [firstName, setFirstName] = useState("")
  const [lastName, setLastName] = useState("")
  const [email, setEmail] = useState("")
  const [phoneNumber, setPhoneNumber] = useState("")
  const [customerError, setCustomerError] = useState("")

  const navigate = useNavigate()

  const handleSubmit = async (event: React.SubmitEvent<HTMLFormElement>) => {
    event.preventDefault()

    setCustomerError("")

    const token = localStorage.getItem("token")

    if (!token) {
      setCustomerError("You must be logged in to create a customer.")
      return
    }

    const customer = {
      firstName: firstName.trim(),
      lastName: lastName.trim(),
      email: email.trim(),
      phoneNumber: phoneNumber.trim()
    }

    try 
    {
      const response = await fetch(`/api/customers`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${token}`
        },
        body: JSON.stringify(customer)
      })

      if(!response.ok)
      {
        setCustomerError("Unable to create customer.")
        return
      }

      navigate("/customers")
    }
    catch 
    {
      setCustomerError("Unable to connect to server.")
    }
  }

  return (
     <div className="add-customer-page">
      <div className="add-customer-header">
        <h1>Add Customer</h1>
      </div>
      
      {customerError && (
        <p className="validation-error">
          {customerError}
        </p>
      )}

      <form className="add-customer-form" onSubmit={handleSubmit}>
        <label>First Name</label>
        <input
          required
          type="text"
          placeholder="First name"
          value={firstName}
          onChange={(e) => setFirstName(e.target.value)}
        />

        <label>Last Name</label>
        <input
          required
          type="text"
          placeholder="Last name"
          value={lastName}
          onChange={(e) => setLastName(e.target.value)}
        />

        <label>Email</label>
        <input
          type="email"
          placeholder="Email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
        />

        <label>Phone Number</label>
        <input
          required
          type="text"
          placeholder="Phone number"
          value={phoneNumber}
          onChange={(e) => setPhoneNumber(e.target.value)}
        />

        <button type="submit">Create Customer</button>
      </form>
    </div>
  )
}

export default AddCustomer