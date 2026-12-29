import { useEffect, useState } from "react"
import { useNavigate } from "react-router-dom"
import "./Customers.css"

type Customer = {
  customerId: number
  firstName: string
  lastName: string
  email: string
  phoneNumber: string
}

function Customers() {

  const [customerError, setCustomerError] = useState("")
  const [customers, setCustomers] = useState<Customer[]>([])

  const navigate = useNavigate()

  useEffect(() => {
    const getCustomers = async () => {
      setCustomerError("")

      const token = localStorage.getItem("token")

      if (!token) {
        setCustomerError("You must be logged in to view customers.")
        return
      }
      try
      {
        const response = await fetch(`/api/customers`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        }
        )

        if(!response.ok)
        {
          setCustomerError("Unable to retrieve customers.")
          return
        }

        const data = await response.json()

        setCustomers(data)
      }
      catch
      {
        setCustomerError("Unable to connect to server.")
      }
    }
    getCustomers()
  }, [])

  return (
    <div className="customer-page">
      <div className="customer-header">
        <h1>Customers</h1>

        <button
          className="add-customer-button"
          onClick={() => navigate("/customers/add")}
        >
          Add Customer
        </button>
      </div>

      {customerError && <p>{customerError}</p>}

      {!customerError && customers.length === 0 && (
        <p>No customers found.</p>
      )}

      {customers.map(customer => (
        <div className="customer-card" 
        key={customer.customerId}
        onClick={() => navigate(`/customers/${customer.customerId}`)}
        >
          <div>
            <span>Name</span>
            <p>{customer.firstName} {customer.lastName}</p>
          </div>
          <div>
            <span>Email</span>
            <p>{customer.email}</p>
          </div>
          <div>
            <span>Phone Number</span>
            <p>{customer.phoneNumber}</p>
          </div>
        </div>
      ))}
    </div>
  )
}

export default Customers