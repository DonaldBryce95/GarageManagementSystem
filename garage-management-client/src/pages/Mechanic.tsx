import { useEffect, useState } from "react"
import * as signalR from "@microsoft/signalr"
import './Mechanic.css'

type PagedResult<T> = {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

type Mechanic = {
  mechanicId: number
  firstName: string
  lastName: string
  bookings: Booking[]
}

type Booking = {
  bookingId: number
  bookingStatus: BookingStatus
  bookingType: BookingType
  mechanicTaskStatus: number | null
  appointmentDate: string
  endDateTime: string 
}

const MechanicTaskStatus = {
  Pending: 0,
  Accepted: 1,
  Rejected: 2,
  Completed: 3
} as const

const mechanicTaskStatusNames = [
  "Pending",
  "Accepted",
  "Rejected",
  "Completed"
]

const BookingStatus = {
  Pending: 0,
  Confirmed:  1,
  AwaitingRepair: 2,
  Completed: 3
} as const

type BookingStatus = typeof BookingStatus[keyof typeof BookingStatus]

const BookingType = {
  Service: 0,
  Repair: 1
} as const

const bookingStatusNames = [
  "Pending",
  "Confirmed",
  "Awaiting Repair",
  "Completed"
]

const bookingTypeNames = [
  "Service",
  "Repair"
]

type BookingType = typeof BookingType[keyof typeof BookingType]

function Mechanic() {

  const [mechanics, setMechanics] = useState<PagedResult<Mechanic> | null>(null)
  const [mechanicError, setMechanicError] = useState("")
  const [taskError, setTaskError] = useState("")
  const [taskMessage, setTaskMessage] = useState("")
  const [showCompleted, setShowCompleted] = useState(false)
  const [page, setPage] = useState(1)
  const [pageSize] = useState(9)

  useEffect(() => {
    const token = localStorage.getItem("token")

    if (!token) {
      setMechanicError("You must be logged in to view mechanic details.")
      return
    }
    const getMechanics = async () => {
      setMechanicError("")
      setMechanics(null)

      try
      {
        const response = await fetch(`/api/mechanics?page=${page}&pageSize=${pageSize}`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        }
        )

        if(!response.ok)
        {
          setMechanicError("Unable to get mechanics.")
          return
        }

        const data = await response.json()

        setMechanics(data)
      }
      catch
      {
        setMechanicError("Unable to connect to server.")
      }
    }

    getMechanics()

    const connection = new signalR.HubConnectionBuilder()
      .withUrl("/hubs/staff", {
        accessTokenFactory: () => token
      })
      .withAutomaticReconnect()
      .build()

      connection.on("TaskCompleted", (event: { bookingId: number }) => {
        setMechanics(prevMechanics =>
          prevMechanics ? {
            ...prevMechanics,
            items: prevMechanics.items.map(mechanic => ({
              ...mechanic,
              bookings: mechanic.bookings.map(booking =>
                booking.bookingId === event.bookingId
                  ? {
                      ...booking,
                      mechanicTaskStatus: MechanicTaskStatus.Completed,
                      bookingStatus: BookingStatus.Completed
                    }
                  : booking
              )
            }))
          } : prevMechanics
        )
      })

      connection.start()
        .catch(error => console.error("SignalR connection error:", error))

      return () => {
        connection.stop()
      }
  }, [page, pageSize])

  const handleSendTask = async (bookingId: number) => {
    setTaskError("")
    setTaskMessage("")
    setMechanicError("")

    const token = localStorage.getItem("token")

    if (!token) {
      setTaskError("You must be logged in to send task.")
      return
    }

    if(!bookingId) return

    try 
    {
      const response = await fetch(`/api/bookings/${bookingId}/tasks`, {
        method: "POST",
        headers: {
          Authorization: `Bearer ${token}`
        }
      })

      if(!response.ok)
      {
        setTaskError("Unable to send task.")
        return
      }

      setMechanics(prevMechanics =>
        prevMechanics ? {
          ...prevMechanics,
          items: prevMechanics.items.map(mechanic => ({
            ...mechanic,
            bookings: mechanic.bookings.map(booking =>
              booking.bookingId === bookingId
                ? { ...booking, mechanicTaskStatus: MechanicTaskStatus.Pending }
                : booking
            )
          }))
        } : prevMechanics
      )

      setTaskMessage("Task sent successfully.")
    }
    catch 
    {
      setTaskError("Unable to connect to server.")
    }
  }
  return (
    <div className="mechanics-page">
      {mechanicError && <p>{mechanicError}</p>}
      {taskError && <p>{taskError}</p>}
      {taskMessage && <p>{taskMessage}</p>}

      <h1>Mechanics</h1>

      {!mechanicError && mechanics?.items.length === 0 && (
        <p>No mechanics found.</p>
      )}

      <button
        className="completed-toggle-button"
        onClick={() => setShowCompleted(prev => !prev)}
      >
        {showCompleted ? "Hide Completed Tasks" : "Show Completed Tasks"}
      </button>

      <div className="mechanic-list">
        {mechanics?.items.map(mechanic => (
          <div key={mechanic.mechanicId}>
            <h2>{mechanic.firstName} {mechanic.lastName}</h2>

            <div className="mechanic-bookings">
              {mechanic.bookings.filter(
                booking =>
                  showCompleted ||
                  booking.mechanicTaskStatus !== MechanicTaskStatus.Completed
              ).length === 0 ? (
                <p className="no-bookings">No bookings assigned.</p>
              ) : (
                mechanic.bookings
                  .filter(
                    booking =>
                      showCompleted ||
                      booking.mechanicTaskStatus !== MechanicTaskStatus.Completed
                  )
                  .map(booking => (
                    <div className="mechanic-booking" key={booking.bookingId}>
                      <div className="booking-info">
                        <h3>{bookingTypeNames[booking.bookingType]}</h3>
                        <p>
                          {new Date(booking.appointmentDate).toLocaleDateString()}
                        </p>
                        <p>
                          {new Date(booking.appointmentDate).toLocaleTimeString([], {
                            hour: "2-digit",
                            minute: "2-digit"
                          })}
                          {" - "}
                          {new Date(booking.endDateTime).toLocaleTimeString([], {
                            hour: "2-digit",
                            minute: "2-digit"
                          })}
                        </p>
                      </div>
                      
                      <span className={`booking-status status-${booking.bookingStatus}`}>
                        {bookingStatusNames[booking.bookingStatus]}
                      </span>

                      {booking.mechanicTaskStatus !== null && (
                        <span>
                          Task: {mechanicTaskStatusNames[booking.mechanicTaskStatus]}
                        </span>
                      )}

                      {booking.bookingStatus === BookingStatus.Confirmed &&
                        booking.mechanicTaskStatus === null && (
                        <button
                            className="send-task-button"
                            onClick={() => handleSendTask(booking.bookingId)}
                          >
                            Send Task
                        </button>
                      )}
                  </div>
                ))
              )}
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
          Page {mechanics?.page ?? 1} of {mechanics?.totalPages ?? 1}
        </span>

        <button
          disabled={!mechanics || page >= mechanics.totalPages}
          onClick={() => setPage(page + 1)}
        >
          Next
        </button>
      </div>
      </div>
    </div>
  )
}

export default Mechanic