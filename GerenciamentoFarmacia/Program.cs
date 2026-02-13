using PharmacyManagement;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");
        Console.WriteLine("==================================================");
        Console.WriteLine("          SISTEMA DE GESTÃO FARMACÊUTICA          ");
        Console.WriteLine("==================================================\n");
        List<Medication> medications = new List<Medication>();

        try
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("1. CADASTRANDO MEDICAMENTOS...");
            Console.ResetColor();

            DateOnly today = DateOnly.FromDateTime(DateTime.Now);
            DateOnly nextYear = today.AddYears(1);
            var referenceMed = new ReferenceMedication(
                originalBrand: "Dog-tor's Choice",
                patent: "K9-2024-US",
                factoryPrice: 50.00m,
                importCost: 10.00m,
                additionalTax: 5.00m,
                requirePrescription: false,
                name: "Bark-a-mol 750mg",
                barcode: "7891234567895",
                manufacturer: "Lab-radors Inc",
                expirationDate: nextYear,
                id: 1,
                inventoryCount: 100
            );
            var genericMed = new GenericMedication(
                activeIngredient: "Paracetamol",
                dosage: "750mg",
                quantityOfPills: 20,
                factoryPrice: 15.00m,
                name: "Paracetamol Genérico",
                barcode: "1234567890128",
                manufacturer: "Wolfare Group",
                expirationDate: nextYear.AddMonths(6),
                id: 2,
                inventoryCount: 200
            );
            var compoundedMed = new CompoundedMedication(
                responsiblePharmacist: "Dra. Owlivia Bird",
                customFormula: "Ureia 10% + Creme Base",
                compoundingDate: today,
                ingredientCost: 20.00m,
                preparationTime: 2,
                shelfLife: 60,
                name: "Creme Hidratante Manipulado",
                barcode: "9780201379624",
                manufacturer: "Farmácia Local",
                expirationDate: today.AddDays(60),
                id: 3,
                inventoryCount: 5
            );
            medications.Add(referenceMed);
            medications.Add(genericMed);
            medications.Add(compoundedMed);
            Console.WriteLine("-> Medicamentos cadastrados com sucesso!\n");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("2. RELATÓRIO DE ESTOQUE E PREÇOS");
            Console.ResetColor();

            foreach (var med in medications)
            {
                Console.WriteLine("--------------------------------------------------");
                med.ShowDetails();
                Console.WriteLine("--------------------------------------------------");
            }
            Console.WriteLine("");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("3. SIMULAÇÃO DE OPERAÇÕES");
            Console.ResetColor();

            Console.Write($"Tentando vender 5 unidades de {referenceMed.Name}... ");
            referenceMed.SellFromInventory(5);

            Console.Write($"Chegou carregamento de 50 unidades de {genericMed.Name}... ");
            genericMed.Restock(50);

            Console.Write($"\nTentando vender 1000 unidades de {compoundedMed.Name}... ");
            try
            {
                compoundedMed.SellFromInventory(1000);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[BLOQUEIO] O sistema impediu a venda: {ex.Message}");
                Console.WriteLine("(Mensagem para o usuário: Estoque insuficiente!)");
                Console.ResetColor();
            }
            Console.WriteLine("");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("4. TESTE DE INTEGRIDADE (CRASH TEST)");
            Console.ResetColor();
            Console.WriteLine("Tentando cadastrar um remédio com código de barras falso (111)...");

            var invalidMed = new GenericMedication(
                activeIngredient: "Erro",
                dosage: "500mg",
                quantityOfPills: 10,
                factoryPrice: 5.00m,
                name: "ErroGenérico",
                barcode: "111",
                manufacturer: "ErroLab",
                expirationDate: nextYear,
                id: 99,
                inventoryCount: 10
            );
        }
        catch (ArgumentException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ERRO ESPERADO] Falha na criação do objeto:");
            Console.WriteLine($"Motivo: {ex.Message}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro genérico não esperado: {ex.Message}");
        }
        Console.WriteLine("\n==================================================");
        Console.WriteLine("   FIM DA EXECUÇÃO - PRESSIONE QUALQUER TECLA   ");
        Console.WriteLine("==================================================");
        Console.ReadKey();
    }
}