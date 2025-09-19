/** My account page */
class MyAccount {
    /**
     * sets variables
     */
    constructor() {
        const cookies = new CookieHandler().getCookies();
        this.email = cookies["email"];
        this.customerId = cookies["customerId"];
        this.userType = cookies["userType"];
        this.users = [];
        this.columnDefs = [
            {
                headerName: "NAME", 
                field: "name", 
                cellClass: ['table-column'], 
                width: 150, 
            },
            {
                headerName: "EMAIL", 
                field: "email", 
                cellClass: ['table-column'], 
                width: 280, 
                editable: ({data}) => 
                // if it's their own email, let them edit
                data.email.toUpperCase() === this.email.toUpperCase() ? true : false,
            },
            {
                headerName: "ROLE", 
                field: "role", 
                cellClass: ['table-column'], 
                width: 100,
            },
            {
                headerName: "PASSWORD", 
                field: "password", 
                cellClass: ['table-column', 'reset-pass-button'], 
                width: 100,
            },
            {
                headerName: "DELETE", 
                field: "delete", 
                cellClass: ['table-column', 'reset-pass-button'], 
                width: 100,
            },
            {
                headerName: "loginId", 
                field: "loginId", 
                hide: true,
                width: 0,
            }
        ];

        this.init = this.init.bind(this);
        this.init();
    }

    /**
     * initializes common js components and the table
     */
    init = () => {
        new NavBar(false, false);
        new CompanyHeader();
        axios.get(app.data.config.apiUrl + "customer/" + this.customerId + "/logins")
        .then(res =>{
            const hasAuthority = (email, userType) => {
                let permission = false;
                if (email.toUpperCase() === this.email.toUpperCase()){
                    permission = true;
                }else if (this.userType === '1' && userType === 2){
                    permission = true;
                }
                return permission;
            } 
            // const users = []; 
            let { logins } = res.data;
            for (const user of logins){
                const { name, email, loginType, loginId } = user;
                const authority = hasAuthority(email, loginType);
                this.users.push({
                    name: name,
                    email: email,
                    role: loginType === 2 ? "Report User" : "Admin",
                    password: authority ? "RESET" : '',
                    delete: authority ? "DELETE" : '',
                    loginId
                });
            }
            this.createTables();
            this.myAccountTable.createTable();
        })
        .catch(err =>{
            console.log(err);
            //alert("dfkajdslkfja;lkds")
        })
    }

    /**
     * Creates the table
     */
    createTables = () =>{
        const userEmail = this.email;
        const optionToAdd = {
            onCellClicked: info =>{
                const { colId } = info.column;
                const { data } = info;
                if(colId === "password") {
                    if (data.password === "RESET"){
                        window.localStorage.setItem('emailPassToChange', info.data.email);
                        window.location = `https://${window.location.host}/updatepassword`;
                    }
                }else if(colId === "delete") {
                    if (data.delete === "DELETE"){
                        if(confirm("Are you sure you would like to delete this user?")){
                            axios.delete(`${app.data.config.apiUrl}customer/${this.customerId}/logins/${data.loginId}/delete`)
                            .then(res =>{
                                let updatedUsers = this.users.filter(function({email}) {
                                    return email.toUpperCase() !== userEmail.toUpperCase();
                                })
                                info.api.setRowData(updatedUsers);
                            })
                            .catch(err =>{
                                console.log(err);
                            })
                        }
                    }
                }
            }
        }
        this.myAccountTable = new Table(
            this.users,
            this.columnDefs,
            document.getElementById('accounts-grid'),
            optionToAdd
        );
    }
}