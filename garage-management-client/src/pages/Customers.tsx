import { useEffect, useState } from "react"
import { useNavigate } from "react-router-dom"
import "./Customers.css"

type PagedResult<T> = {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

type Customer = {
  customerId: number
  firstName: string
  lastName: string
  email: string
  phoneNumber: string
}

function Customers() {

  const [customerError, setCustomerError] = useState("")
  const [customers, setCustomers] = useState<PagedResult<Customer> | null>(null)
  const [searchTerm, setSearchTerm] = useState("")
  const [debouncedSearchTerm, setDebouncedSearchTerm] = useState("")
  const [page, setPage] = useState(1)
  const [pageSize] = useState(9)

  const navigate = useNavigate()

  useEffect(() => {
    const timeout = setTimeout(() => {
      setDebouncedSearchTerm(searchTerm)
      setPage(1)
    }, 300)

    return () => clearTimeout(timeout)
  }, [searchTerm])

  useEffect(() => {
    const token = localStorage.getItem("token")

    if (!token) {
      setCustomerError("You must be logged in to view customers.")
      return
    }
    const getCustomers = async () => {
      setCustomerError("")
      setCustomers(null)

      const url = debouncedSearchTerm
        ? `/api/customers/search?page=${page}&pageSize=${pageSize}&searchTerm=${encodeURIComponent(debouncedSearchTerm)}`
        : `/api/customers?page=${page}&pageSize=${pageSize}`

      try
      {
        const response = await fetch(url, {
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
  }, [page, pageSize, debouncedSearchTerm])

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

        <div className="customer-search">
          <input
            type="text"
            placeholder="Search customers by name..."
            value={searchTerm}
            onChange={e => setSearchTerm(e.target.value)}
          />
        </div>

      {customerError && <p>{customerError}</p>}

      {!customerError && customers?.items.length === 0 && (
        <p>No customers found.</p>
      )}

      {customers?.items.map(customer => (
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
      <div className="pagination">
        <button
          disabled={page === 1}
          onClick={() => setPage(page - 1)}
        >
          Previous
        </button>

        <span>
          Page {customers?.page ?? 1} of {customers?.totalPages ?? 1}
        </span>

        <button
          disabled={!customers || page >= customers.totalPages}
          onClick={() => setPage(page + 1)}
        >
          Next
        </button>
      </div>
    </div>
  )
}

export default Customers