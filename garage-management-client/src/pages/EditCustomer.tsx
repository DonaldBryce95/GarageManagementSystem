import { useEffect, useState, type SubmitEvent } from "react"
import { useParams, useNavigate } from "react-router-dom"
import './EditCustomer.css'

type Customer = {
  customerId: number
  firstName: string
  lastName: string
  email: string
  phoneNumber: string
}

function EditCustomer() {
  const [customer, setCustomer] = useState<Customer | null>(null)
  const [customerError, setCustomerError] = useState("")
  const [saveError, setSaveError] = useState("")

  const [firstName, setFirstName] = useState("")
  const [lastName, setLastName] = useState("")
  const [email, setEmail] = useState("")
  const [phoneNumber, setPhoneNumber] = useState("")

  const { customerId } = useParams()
  const navigate = useNavigate()

  useEffect(() => {
    const getCustomer = async () => {

      setCustomerError("")

      const token = localStorage.getItem("token")

      if (!token) {
        setCustomerError("You must be logged in to view customers.")
        return
      }

      const id = Number(customerId)

      if (!Number.isInteger(id) || id <= 0) {
        setCustomerError("Invalid customer ID.")
        return
      }
      try
      {
        const response = await fetch(`/api/customers/${id}`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        }  
        )

        if(!response.ok)
        {
          setCustomerError("Unable to get customer.")
          return
        }

        const data = await response.json()

        setCustomer(data)

        setFirstName(data.firstName)
        setLastName(data.lastName)
        setEmail(data.email)
        setPhoneNumber(data.phoneNumber)
      }
      catch
      {
        setCustomerError("Unable to connect to server.")
      }
    }

    getCustomer()
  }, [customerId])

  const handleSubmit = async (e: SubmitEvent<HTMLFormElement>) => {
    e.preventDefault()
    setSaveError("")
    setCustomerError("")

    const token = localStorage.getItem("token")

    if (!token) {
      setCustomerError("You must be logged in to edit customer details.")
      return
    }

    if(!customer) return

    try
    {
      const response = await fetch(`/api/customers/${customer.customerId}`, 
        {
          method: "PUT",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`
          },
          body: JSON.stringify({
            firstName: firstName.trim(),
            lastName: lastName.trim(),
            email: email.trim(),
            phoneNumber: phoneNumber.trim()
          })
        }
      )

      if(!response.ok)
      {
        setSaveError("Unable to update customer.")
        return
      }

      navigate(`/customers/${customer.customerId}`)
    }
    catch
    {
      setSaveError("Unable to connect to server.")
    }
  }
  return (
    <div className="edit-customer-page">
      {customerError && <p>{customerError}</p>}
      {saveError && <p>{saveError}</p>}

      <h1>Edit Customer</h1>

      {customer && (
        <form className="edit-customer-form" onSubmit={handleSubmit}>
          <div>
            <label htmlFor="firstName">First Name</label>
            <input
              id="firstName"
              name="firstName"
              type="text"
              value={firstName}
              onChange={e => setFirstName(e.target.value)}
              required
            />
          </div>

          <div>
            <label htmlFor="lastName">Last Name</label>
            <input
              id="lastName"
              name="lastName"
              type="text"
              value={lastName}
              onChange={e => setLastName(e.target.value)}
              required
            />
          </div>

          <div>
            <label htmlFor="email">Email</label>
            <input
              id="email"
              name="email"
              type="email"
              value={email}
              onChange={e => setEmail(e.target.value)}
            />
          </div>

          <div>
            <label htmlFor="phoneNumber">Phone Number</label>
            <input
              id="phoneNumber"
              name="phoneNumber"
              type="tel"
              value={phoneNumber}
              onChange={e => setPhoneNumber(e.target.value)}
              required
            />
          </div>

          <button type="submit">Save Changes</button>
        </form>
      )}
    </div>
  )
}

export default EditCustomer