package controllers

import (
	"errors"
	"net/http"
	"strings"

	"myserver/db"
	"myserver/models"

	"github.com/labstack/echo/v5"
	"golang.org/x/crypto/bcrypt"
	"gorm.io/gorm"
)

type AuthController struct {
	database *db.DB
}

func NewAuthController(database *db.DB) *AuthController {
	return &AuthController{database: database}
}

type LoginRequest struct {
	Username string `json:"username"`
	Password string `json:"password"`
}

type LoginResponse struct {
	Username    string `json:"username"`
	DisplayName string `json:"displayName"`
	Role        string `json:"role"`
}

type RegisterRequest struct {
	Username    string `json:"username"`
	Password    string `json:"password"`
	DisplayName string `json:"displayName"`
}

type RegisterResponse struct {
	Username    string `json:"username"`
	DisplayName string `json:"displayName"`
	Role        string `json:"role"`
}

// 登录
func (controller *AuthController) Login(c *echo.Context) error {
	var request LoginRequest
	if err := c.Bind(&request); err != nil {
		return c.JSON(http.StatusBadRequest, map[string]string{
			"message": "请求格式错误",
		})
	}

	request.Username = strings.TrimSpace(request.Username)
	if request.Username == "" || request.Password == "" {
		return c.JSON(http.StatusBadRequest, map[string]string{
			"message": "用户名和密码不能为空",
		})
	}

	var user models.User
	result := controller.database.
		Where("username = ?", request.Username).
		First(&user)

	if errors.Is(result.Error, gorm.ErrRecordNotFound) {
		return c.JSON(http.StatusUnauthorized, map[string]string{
			"message": "用户名或密码错误",
		})
	}
	if result.Error != nil {
		return c.JSON(http.StatusInternalServerError, map[string]string{
			"message": "登录验证失败",
		})
	}

	if !user.Enabled {
		return c.JSON(http.StatusForbidden, map[string]string{
			"message": "该账号已被禁用",
		})
	}

	if err := bcrypt.CompareHashAndPassword(
		[]byte(user.PasswordHash),
		[]byte(request.Password),
	); err != nil {
		return c.JSON(http.StatusUnauthorized, map[string]string{
			"message": "用户名或密码错误",
		})
	}

	return c.JSON(http.StatusOK, LoginResponse{
		Username:    user.Username,
		DisplayName: user.DisplayName,
		Role:        user.Role,
	})
}

// 注册
func (controller *AuthController) Register(c *echo.Context) error {
	var request RegisterRequest
	if err := c.Bind(&request); err != nil {
		return c.JSON(http.StatusBadRequest, map[string]string{
			"message": "请求格式错误",
		})
	}

	request.Username = strings.TrimSpace(request.Username)
	request.DisplayName = strings.TrimSpace(request.DisplayName)

	if request.Username == "" || request.Password == "" {
		return c.JSON(http.StatusBadRequest, map[string]string{
			"message": "用户名和密码不能为空",
		})
	}
	if len(request.Password) < 8 {
		return c.JSON(http.StatusBadRequest, map[string]string{
			"message": "密码长度不能少于8位",
		})
	}
	if request.DisplayName == "" {
		request.DisplayName = request.Username
	}

	var existingUser models.User
	result := controller.database.
		Where("username = ?", request.Username).
		First(&existingUser)

	if result.Error == nil {
		return c.JSON(http.StatusConflict, map[string]string{
			"message": "用户名已存在",
		})
	}
	if !errors.Is(result.Error, gorm.ErrRecordNotFound) {
		return c.JSON(http.StatusInternalServerError, map[string]string{
			"message": "用户检查失败",
		})
	}

	passwordHash, err := bcrypt.GenerateFromPassword(
		[]byte(request.Password),
		bcrypt.DefaultCost,
	)
	if err != nil {
		return c.JSON(http.StatusInternalServerError, map[string]string{
			"message": "密码处理失败",
		})
	}

	user := models.User{
		Username:     request.Username,
		PasswordHash: string(passwordHash),
		DisplayName:  request.DisplayName,
		Role:         "operator",
		Enabled:      true,
	}

	if err := controller.database.Create(&user).Error; err != nil {
		return c.JSON(http.StatusInternalServerError, map[string]string{
			"message": "用户注册失败",
		})
	}

	return c.JSON(http.StatusCreated, RegisterResponse{
		Username:    user.Username,
		DisplayName: user.DisplayName,
		Role:        user.Role,
	})
}

func (controller *AuthController) Logout(c *echo.Context) error {
	return c.JSON(http.StatusOK, map[string]string{
		"message": "退出登录成功",
	})
}
