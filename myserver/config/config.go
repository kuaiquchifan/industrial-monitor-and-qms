package config

import (
	"log"
	"os"
	"strconv"
	"time"

	"github.com/joho/godotenv"
)

type Config struct {
	Host            string
	Port            int
	User            string
	Password        string
	DBName          string
	SSLMode         string
	MaxIdleConns    int
	MaxOpenConns    int
	ConnMaxLifetime time.Duration
}

func LoadConfig() *Config {
	_ = loadDotEnv()

	port := getEnvInt("DB_PORT", 5432)
	maxIdle := getEnvInt("DB_MAX_IDLE_CONNS", 10)
	maxOpen := getEnvInt("DB_MAX_OPEN_CONNS", 100)
	lifetime := getEnvInt("DB_CONN_MAX_LIFETIME", 3600)

	return &Config{
		Host:            getEnv("DB_HOST", "localhost"),
		Port:            port,
		User:            getEnv("DB_USER", "postgres"),
		Password:        getEnv("DB_PASSWORD", "123456"),
		DBName:          getEnv("DB_NAME", "industrial_monitor_and_qms_data"),
		SSLMode:         getEnv("DB_SSLMODE", "disable"),
		MaxIdleConns:    maxIdle,
		MaxOpenConns:    maxOpen,
		ConnMaxLifetime: time.Duration(lifetime) * time.Second,
	}
}

func loadDotEnv() error {
	if err := godotenv.Load(); err != nil {
		log.Println("未找到 .env 文件，使用环境变量")
		return err
	}
	return nil
}

func getEnv(key, defaultValue string) string {
	if value := os.Getenv(key); value != "" {
		return value
	}
	return defaultValue
}

func getEnvInt(key string, defaultValue int) int {
	value := getEnv(key, strconv.Itoa(defaultValue))
	result, err := strconv.Atoi(value)
	if err != nil {
		log.Printf("%s 配置无效，使用默认值 %d", key, defaultValue)
		return defaultValue
	}
	return result
}
