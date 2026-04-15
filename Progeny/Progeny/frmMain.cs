using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;


namespace Progeny
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {


            Application.Exit();




        }

        private void frmMain_Load(object sender, EventArgs e)
        {



            MdiClient mdiclient=default(MdiClient);

            foreach (Control Ctrl in this.Controls)
            {

                mdiclient = Ctrl as MdiClient;
                if (mdiclient != null)

                    break; // Todo: Was : Exit For


               
               
                

            }

           


            if (mdiclient != null)
            {

                mdiclient.BackColor = Color.LightBlue;

            }

            //frmLgin login = new frmLgin();
            //maincity.MdiParent = this;
            //login.ShowDialog();

           

        }

        private void cityToolStripMenuItem_Click(object sender, EventArgs e)
        {
      
            CityMaster maincity = new CityMaster();
            maincity.MdiParent = this;
            maincity.Show();

           
        }

        private void categoryOfGrowthToolStripMenuItem_Click(object sender, EventArgs e)
        {


            
        }

        private void reffToolStripMenuItem_Click(object sender, EventArgs e)


        {
            
            
        }

        private void refDoctorDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

    
        }

        //private void informationToolStripMenuItem_Click(object sender, EventArgs e)
        //{

        //    //frmfinding Inform = new frmfinding();
        //    //Inform.MdiParent = this;
        //    //Inform.Show();

        //    frmTodoTask TodoTask = new frmTodoTask();
        //    TodoTask.MdiParent = this;
        //    TodoTask.Show();
        //}

        private void newUserToolStripMenuItem_Click(object sender, EventArgs e)
        {


            NewUser usr = new NewUser();
            usr.MdiParent = this;
            usr.Show();

        }

        private void milestonesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void diagoniToolStripMenuItem_Click(object sender, EventArgs e)
        {

           


        }

        private void investigationToolStripMenuItem_Click(object sender, EventArgs e)
        {

           




        }

        //private void drugsAndBrandToolStripMenuItem_Click(object sender, EventArgs e)
        //{
            

        //}

        //private void chronicTretmentToolStripMenuItem_Click(object sender, EventArgs e)
        //{


        //    frmDiagRelated chtreatment = new frmDiagRelated();
        //    chtreatment.MdiParent = this;
        //    chtreatment.Show();

        //}

        private void newPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {

            NewPatient patient = new NewPatient();
            patient.MdiParent = this;
            patient.Show();

        }

        private void nonRegisterToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmRegPatient nonregpatient = new frmRegPatient();
            nonregpatient.MdiParent = this;
            nonregpatient.Show();
           }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {

            frmRole newrole = new frmRole();
            newrole.MdiParent = this;
            newrole.Show();

            
        }

        private void userRightsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmRights roleright = new frmRights();
            roleright.MdiParent = this;
            roleright.Show();

        }

        private void prefixToolStripMenuItem_Click(object sender, EventArgs e)
        {


           

        }

        private void calenderToolStripMenuItem_Click(object sender, EventArgs e)
        {

         

        }

        private void thermometerToolStripMenuItem_Click(object sender, EventArgs e)
        {

            

        }

        private void conversionScaleToolStripMenuItem_Click(object sender, EventArgs e)
        {

            
        }

        private void holidaysToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

        }

        private void vaccinesToolStripMenuItem_Click(object sender, EventArgs e)
        {

            

        }

        private void monthlyToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmcalender calender = new frmcalender();
            calender.MdiParent = this;
            calender.Show();

        }

        private void thermometorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmthermometer thermometer = new frmthermometer();
            thermometer.MdiParent = this;
            thermometer.Show();
        }

        private void conversionScaleToolStripMenuItem1_Click(object sender, EventArgs e)
        {


            frmConversionScale conversion = new frmConversionScale();
            conversion.MdiParent = this;
            conversion.Show();

        }

        private void holidayToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmholiday holiday = new frmholiday();
            holiday.MdiParent = this;
            holiday.Show();
        }

        private void clinicalToolStripMenuItem_Click(object sender, EventArgs e)
        {

            CityMaster maincity = new CityMaster();
            maincity.MdiParent = this;
            maincity.Show();

        }

        private void nonCllinicalToolStripMenuItem_Click(object sender, EventArgs e)
        {


            frmprefix fixMaster = new frmprefix();
            fixMaster.MdiParent = this;
            fixMaster.Show();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {


            RefDoctorMaster docmaster = new RefDoctorMaster();
            docmaster.MdiParent = this;
            docmaster.Show();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {


            CatGrowthMaster mcatgowth = new CatGrowthMaster();
            mcatgowth.MdiParent = this;
            mcatgowth.Show();
        }

        //private void toolStripMenuItem6_Click(object sender, EventArgs e)
        //{
        //    frmvaccines vaccines = new frmvaccines();
        //    vaccines.MdiParent = this;
        //    vaccines.Show();



        //}

        //private void toolStripMenuItem7_Click(object sender, EventArgs e)
        //{


        //    Milestones MileSt = new Milestones();
        //    MileSt.MdiParent = this;
        //    MileSt.Show();
        //}

        //private void toolStripMenuItem8_Click(object sender, EventArgs e)
        //{

        //    Diagnosis diag = new Diagnosis();
        //    diag.MdiParent = this;
        //    diag.Show();

        //}

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {


            Investigation Inv = new Investigation();
            Inv.MdiParent = this;
            Inv.Show();
        }

        //private void toolStripMenuItem10_Click(object sender, EventArgs e)
        //{


        //    DrugsAndBrands drgbrand = new DrugsAndBrands();
        //    drgbrand.MdiParent = this;
        //    drgbrand.Show();
        //}

        private void sympoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem15_Click(object sender, EventArgs e)
        {

            RefDoctorMaster doctor = new RefDoctorMaster();
            doctor.MdiParent = this;
            doctor.Show();

        }

        //private void toolStripMenuItem13_Click(object sender, EventArgs e)
        //{

        //    frmvaccines vaccines = new frmvaccines();
        //    vaccines.MdiParent = this;
        //    vaccines.Show();

        //}

        //private void toolStripMenuItem14_Click(object sender, EventArgs e)
        //{

        //    frmDiagRelated diagrelated = new frmDiagRelated();
        //    diagrelated.MdiParent = this;
        //    diagrelated.Show();

        //}

        //private void toolStripMenuItem12_Click(object sender, EventArgs e)
        //{
        //    frmfinding finding = new frmfinding();
        //    finding.MdiParent = this;
        //    finding.Show();
        //}

        //private void toolStripMenuItem11_Click(object sender, EventArgs e)
        //{

        //    frmsymptoms symptoms = new frmsymptoms();
        //    symptoms.MdiParent = this;
        //    symptoms.Show();
            
        //}

        private void regularPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRegPatient regpatient = new frmRegPatient();
            regpatient.MdiParent = this;
            regpatient.Show();

        }

        private void premadePreToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmChargePatient chargepatient = new frmChargePatient();
            chargepatient.MdiParent = this;
            chargepatient.Show();

        }

        //private void investToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frmdiet diet = new frmdiet();
        //    diet.MdiParent = this;
        //    diet.Show();



        //}

        //private void toolStripMenuItem16_Click(object sender, EventArgs e)
        //{
        //    frmmanagement management = new frmmanagement();
        //    management.MdiParent = this;
        //    management.Show();



        //}

        //private void toolStripMenuItem17_Click(object sender, EventArgs e)
        //{
        //    frmprescription prescription = new frmprescription();
        //    prescription.MdiParent = this;
        //    prescription.Show();


        //}

       

        private void toolStripMenuItem19_Click(object sender, EventArgs e)
        {
            frmChangepwd changepwd = new frmChangepwd();
            changepwd.MdiParent = this;
            changepwd.Show();
        }

        private void backupToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmbackupdatabase backupdatabse = new frmbackupdatabase();
            backupdatabse.MdiParent = this;
            backupdatabse.Show();

        }

        private void restoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRestoredatabase restoredatabase = new frmRestoredatabase();
            restoredatabase.MdiParent = this;
            restoredatabase.Show();
        }

        private void configurationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmConfiguration Configuration = new frmConfiguration();
            Configuration.MdiParent = this;
            Configuration.Show();

        }

        private void historyCodeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmhostorycodes historycode = new frmhostorycodes();
            historycode.MdiParent = this;
            historycode.Show();

        }

        //private void vaToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frmVaccSchedule Vaccsch = new frmVaccSchedule();
        //    Vaccsch.MdiParent = this;
        //    Vaccsch.Show();
        //}

        //private void dailyVaccinesToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frmVaccGiven VaccGiven = new frmVaccGiven();
        //    VaccGiven.MdiParent = this;
        //    VaccGiven.Show();
        //}

        private void consultancyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frmPatientConsult PatientConsult = new frmPatientConsult();
            //PatientConsult.MdiParent = this;
            //PatientConsult.Show();
            
        }

        private void patientQueryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frmpatientquery patientquery = new frmpatientquery();
            //patientquery.MdiParent = this;
            //patientquery.Show();
            
        }

        //private void chargeToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frmChargeDateWise ChargeDateWise = new frmChargeDateWise();
        //    ChargeDateWise.MdiParent = this;
        //    ChargeDateWise.Show();
        //}

        private void patientQueryToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //frmpatientquery patientquery = new frmpatientquery();
            //patientquery.MdiParent = this;
            //patientquery.Show();
            
        }

        private void girlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frmfindgirls findgirls = new frmfindgirls();
            //findgirls.MdiParent = this;
            //findgirls.Show();
        }

        private void boysToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frmfindboys findboys = new frmfindboys();
            //findboys.MdiParent = this;
            //findboys.Show();
        }

        private void birthdayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frmbirthday bithdays = new frmbirthday();
            //bithdays.MdiParent = this;
            //bithdays.Show();
        }

        //private void vaccineRegisterToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frmVaccRegister VaccRegister = new frmVaccRegister();
        //    VaccRegister.MdiParent = this;
        //    VaccRegister.Show();
        //}

        private void staToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //frmstaticalanalysis staticalanalysis = new frmstaticalanalysis();
            //staticalanalysis.MdiParent = this;
            //staticalanalysis.Show();
        }

        //private void diagnosisInPeriodToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    frmDiagnosisInPeriod DiagnosisInPeriod = new frmDiagnosisInPeriod();
        //    DiagnosisInPeriod.MdiParent = this;
        //    DiagnosisInPeriod.Show();
        //}

      


     
    }
}
