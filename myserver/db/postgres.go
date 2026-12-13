package db

import (
	"fmt"
	"log"
	"time"

	"myserver/config"
	"myserver/models"

	"gorm.io/driver/postgres"
	"gorm.io/gorm"
	"gorm.io/gorm/logger"
)

type DB struct {
	*gorm.DB
}

var dbInstance *DB

func NewDatabase(cfg *config.Config) (*DB, error) {
	dsn := fmt.Sprintf(
		"host=%s port=%d user=%s password=%s dbname=%s sslmode=%s",
		cfg.Host,
		cfg.Port,
		cfg.User,
		cfg.Password,
		cfg.DBName,
		cfg.SSLMode,
	)

	database, err := gorm.Open(postgres.Open(dsn), &gorm.Config{
		Logger: logger.Default.LogMode(logger.Info),
		NowFunc: func() time.Time {
			return time.Now().Local()
		},
	})
	if err != nil {
		return nil, fmt.Errorf("连接数据库失败: %w", err)
	}

	sqlDB, err := database.DB()
	if err != nil {
		return nil, fmt.Errorf("获取数据库实例失败: %w", err)
	}

	sqlDB.SetMaxIdleConns(cfg.MaxIdleConns)
	sqlDB.SetMaxOpenConns(cfg.MaxOpenConns)
	sqlDB.SetConnMaxLifetime(cfg.ConnMaxLifetime)

	if err := sqlDB.Ping(); err != nil {
		return nil, fmt.Errorf("数据库连接测试失败: %w", err)
	}

	log.Println("数据库连接成功")
	dbInstance = &DB{DB: database}
	return dbInstance, nil
}

func AutoMigrate(database *DB) error {
	return database.AutoMigrate(
		&models.User{},
		&models.ProductionLine{},
		&models.ProductionPlan{},
		&models.Material{},
		&models.Equipment{},
		&models.WorkOrder{},
		&models.QualityInspection{},
		&models.CostEnergyRecord{},
		&models.EquipmentMonitorRecord{},
	)
}
