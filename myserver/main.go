package main

import (
	"log"

	"myserver/config"
	"myserver/db"
	"myserver/routes"

	"github.com/labstack/echo/v5"
)

func main() {
	cfg := config.LoadConfig()

	database, err := db.NewDatabase(cfg)
	if err != nil {
		log.Fatal(err)
	}

	sqlDB, err := database.DB.DB()
	if err != nil {
		log.Fatal(err)
	}
	defer func() {
		if err := sqlDB.Close(); err != nil {
			log.Printf("关闭数据库连接失败: %v", err)
		}
	}()

	e := echo.New()

	routes.Register(e, database)

	log.Fatal(e.Start(":8080"))
}
