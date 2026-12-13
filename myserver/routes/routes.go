package routes

import (
	"net/http"

	"myserver/controllers"
	"myserver/db"

	"github.com/labstack/echo/v5"
)

func Register(e *echo.Echo, database *db.DB) {
	e.GET("/api/health", health)

	authController := controllers.NewAuthController(database)
	registerAuthRoutes(e, authController)
}

func registerAuthRoutes(e *echo.Echo, auth *controllers.AuthController) {
	group := e.Group("/api")

	group.POST("/login", auth.Login)
	group.POST("/register", auth.Register)
	group.POST("/logout", auth.Logout)
}

func health(c *echo.Context) error {
	return c.JSON(http.StatusOK, map[string]string{
		"status":  "success",
		"message": "Industrial Monitor API is running",
	})
}
