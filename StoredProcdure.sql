USE Panjabi_DB

GO
--1
CREATE PROC spInsertPanjabi @name NVARCHAR(50),
						 @ManufactureDate DATETIME,
						 @InStock BIT,
						 @picture NVARCHAR(30),
						 @PanjabiModelId INT,
						 @brandId INT
AS
BEGIN
	INSERT INTO [dbo].[Panjabis](name,ManufactureDate,InStock,Picture,PanjabiModelId,BrandId) VALUES(@name,@ManufactureDate,@InStock,@picture,@PanjabiModelId,@brandId)
	SELECT SCOPE_IDENTITY() As PanjabiId
	RETURN

END
GO

--Insert Stock
CREATE PROC spInsertStock @size INT,
						  @price DECIMAL(18,2),
						  @quantity INT,
						  @PanjabiId INT
AS
BEGIN
	INSERT INTO Stocks(Size,Price,Quantity,PanjabiId) 
	VALUES(@size,@price,@quantity,@PanjabiId)
	SELECT SCOPE_IDENTITY() As StockId
	RETURN
END
GO
--Delete stock by shoe Id
CREATE PROC spDeleteStockByPanjabiId @panjabiId INT
AS
BEGIN
	DELETE FROM Stocks
	WHERE PanjabiId=@panjabiId
	RETURN
END
GO
--Delete  shoe
CREATE PROC spDeletePanjabi @panjabiId INT
AS
BEGIN
	DELETE FROM Panjabis
	WHERE PanjabiId=@panjabiId
	RETURN
END
GO
--UPDATE Stock
CREATE PROC spUpdatePanjabi @panjabiId INT,
						 @name NVARCHAR(50),
						 @ManufactureDate DATETIME,
						 @InStock BIT,
						 @picture NVARCHAR(30),
						 @PanjabiModelId INT,
						 @brandId INT
AS
BEGIN
	UPDATE Panjabis SET Name=@name,ManufactureDate=@ManufactureDate,InStock=@InStock,Picture=@picture,PanjabiModelId=@PanjabiModelId,BrandId=@brandId
	RETURN
END
GO