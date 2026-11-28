using DemetreProjectC_.Modules;
using DemetreProjectC_.Services;
using DemetreProjectC_.UserInterface;

var fileService = new FileService();
var users = fileService.LoadUsers();
var transactions = fileService.LoadTransactions();
var loans = fileService.LoadLoans();

var sessionService = new SessionService();
var Auth = new Auth(users, fileService);
var transactionService = new TransactionService(transactions, fileService);
var bankService = new BankService(users, fileService, transactionService);
var loanService = new LoanService(loans, users, fileService, transactionService);

var deme = new UI(Auth, bankService, loanService, transactionService, sessionService);
deme.Run();
