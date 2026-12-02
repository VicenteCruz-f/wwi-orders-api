using System;
using System.Collections.Generic;

using System.Text;

namespace Domain
{
    public class ProductEntity
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public int? ColorId { get; private set; }
        public int SupplierId { get; private set; }
        public int QuantityPerOuter { get; private set; }
        public decimal? RecommendedRetailPrice { get; private set; }
        public bool IsChillerStock { get; private set; }
        public int UnitPackageId { get; private set; }
        public int OuterPackageId { get; private set; }
        public int LeadTimeDays { get; private set; }
        public decimal TypicalWeightPerUnit { get; private set; }
        public decimal TaxRate { get; private set; }
        public decimal UnitPrice { get; private set; }
        public int QuantityOnHand { get; private set; }
        public string BinLocation { get; private set; }
        public int ReorderLevel { get; private set; }
        public int TargetStockLevel { get; private set; }


        private List<int> _stockGroupsIds;

        public IReadOnlyCollection<int> StockGroupsIds => _stockGroupsIds.AsReadOnly();

        public ProductEntity(string name, int? colorId, int supplierId, int quantityPerOuter, decimal? recommendedRetailPrice,
            bool isChillerStock, int unitPackageId, int outerPackageId, int leadTimeDays, decimal typicalWeightPerUnit, decimal taxRate,
            decimal unitPrice, IEnumerable<int> stockGroupsIds, string binLocation, int reorderLevel, int targetStockLevel)
        {
            ValidatePrices(unitPrice, recommendedRetailPrice);
            ValidateName(name);
            ValidateTaxRate(taxRate);
            ValidatePerOuter(quantityPerOuter);
            ValidateLeadTime(leadTimeDays);
            ValidateWeight(typicalWeightPerUnit);
            ValidateIDS(supplierId, unitPackageId, outerPackageId, colorId);
            ValidateStockGroups(stockGroupsIds);
            ValidateBinLocation(binLocation);
            ValidateReorderAndTargetStockLevel(reorderLevel, targetStockLevel);

            _stockGroupsIds = new List<int>(stockGroupsIds);
            UnitPrice = unitPrice;
            RecommendedRetailPrice = recommendedRetailPrice;
            Name = name;
            ColorId = colorId;
            SupplierId = supplierId;
            QuantityPerOuter = quantityPerOuter;
            IsChillerStock = isChillerStock;
            UnitPackageId = unitPackageId;
            OuterPackageId = outerPackageId;
            LeadTimeDays = leadTimeDays;
            TypicalWeightPerUnit = typicalWeightPerUnit;
            TaxRate = taxRate;
            //p11
            QuantityOnHand = 0;
            BinLocation = binLocation;
            ReorderLevel = reorderLevel;
            TargetStockLevel = targetStockLevel;
        }

        //p1 , p2 
        private void ValidatePrices(decimal unitPrice, decimal? recommendedRetailPrice)
        {
            
            if (unitPrice <= 0)
            {
                throw new ArgumentException("precio unitario debe ser mayor a 0");
            }

            if(recommendedRetailPrice.HasValue && recommendedRetailPrice < unitPrice)
            {
                throw new ArgumentException("precio unitario debe ser igual o menor a precio recomendado");
            }

        }
        //p3
        public void UpdatePrice(decimal unitPrice, decimal? recommendedRetailPrice)
        {
            ValidatePrices(unitPrice, recommendedRetailPrice);
            UnitPrice = unitPrice;
            RecommendedRetailPrice = recommendedRetailPrice;
        }
        //p4
        private void ValidateName(string name)
        {

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("el nombre del producto es obligatorio");
            }
            if (name.Length > 100)
            {
                throw new ArgumentException("el nombre del producto no puede exceder los 100 caracteres");
            }
        }
        //p5
        private void ValidateTaxRate(decimal taxRate)
        {
            if (taxRate < 0 || taxRate > 100)
            {
                throw new ArgumentException("el impuesto debe estar entre 0 y 100");
            }
        }
        //p6
        private void ValidatePerOuter(int quantityPerOuter)
        {
            if (quantityPerOuter <= 0)
            {
                throw new ArgumentException("la cantidad de unidades por caja debe ser mayor a  0");
            }
        }
        //p7
        private void ValidateLeadTime(int leadTimeDays)
        {
            if (leadTimeDays < 0)
            {
                throw new ArgumentException("el tiempo de entrega no puede ser negativo");
            }
        }
        //p8
        private void ValidateWeight(decimal typicalWeightPerUnit)
        {
            if (typicalWeightPerUnit <= 0)
            {
                throw new ArgumentException("el peso por unidad debe ser mayor a 0");
            }
        }
        //p9
         private void ValidateIDS(int supplierId, int unitPackageId, int outerPackageId, int? colorId)
        {
            if (supplierId <= 0)
            {
                throw new ArgumentException("el id del proveedor debe ser mayor a 0");
            }
            if (unitPackageId <= 0)
            {
                throw new ArgumentException("el id del paquete de unidad debe ser mayor a 0");
            }
            if (outerPackageId <= 0)
            {
                throw new ArgumentException("el id del paquete exterior debe ser mayor a 0");
            }
            if (colorId.HasValue && colorId <= 0)
            {
                throw new ArgumentException("el id del color debe ser mayor a 0");
            }
         }
        
        //p10
        private void ValidateStockGroups(IEnumerable<int> stockGroupsIds)
        {
            if(stockGroupsIds == null)
            {
                throw new ArgumentException("la lista de grupos de stock no puede ser nula");
            }
            if (stockGroupsIds == null || !stockGroupsIds.Any())
            {
                throw new ArgumentException("la lista de grupos de stock no puede estar vacia");
            }
            if (stockGroupsIds.Any(n => n <= 0))
            {
                throw new ArgumentException("los ids de los grupos de stock deben ser mayores a 0");
            }
            if (stockGroupsIds.Count() != stockGroupsIds.Distinct().Count())
            {
                throw new ArgumentException("la lista de grupos de stock no puede contener ids duplicados");
            }
            
        }

        //p11
        private void ValidateBinLocation(string binLocation)
        {

            if (string.IsNullOrWhiteSpace(binLocation))
            {
                throw new ArgumentException("la ubicación en bodega es obligatoria");
            }
            if (binLocation.Length > 20)
            {
                throw new ArgumentException("la ubicación en bodega no puede exceder los 20 caracteres");
            }
        }

        //p12
        private void ValidateReorderAndTargetStockLevel(int reorderLevel, int targetStockLevel)
        {
            if (reorderLevel < 0)
            {
                throw new ArgumentException("el nivel de reorden no puede ser negativo");
            }
            if (targetStockLevel < 0)
            {
                throw new ArgumentException("el nivel de stock objetivo no puede ser negativo");
            }
            if (reorderLevel > targetStockLevel)
            {
                throw new ArgumentException("el nivel de reorden no puede ser mayor que el nivel de stock objetivo");
            }
        }

    }
}
