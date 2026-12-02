using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lr15
{
    /// <summary>
    /// Interaction logic for DogControl.xaml
    /// </summary>
    public partial class DogControl : UserControl
    {

        public static readonly DependencyProperty DogNameProperty;
        public static readonly DependencyProperty BreedProperty;
        public static readonly DependencyProperty ImageProperty;

        public static readonly DependencyProperty DescriptionProperty;
        static DogControl()
        {

            DogNameProperty = DependencyProperty.Register(
                "DogName",
                typeof(string),
                typeof(DogControl),
                new FrameworkPropertyMetadata(
                    string.Empty,
                    FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender
                ));

            BreedProperty = DependencyProperty.Register(
                "Breed", typeof(string), typeof(DogControl),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsRender));

            ImageProperty =
                        DependencyProperty.Register(
                            "Image",
                            typeof(ImageSource),
                            typeof(DogControl),
                            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

            DescriptionProperty = DependencyProperty.Register(
                "Description", typeof(string), typeof(DogControl),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));
        }

        public string DogName
        {
            get { return (string)GetValue(DogNameProperty); }
            set { SetValue(DogNameProperty, value); }
        }

        public string Breed
        {
            get { return (string)GetValue(BreedProperty); }
            set { SetValue(BreedProperty, value); }
        }

        public ImageSource Image 
        {
            get { return (ImageSource)GetValue(ImageProperty); }
            set { SetValue(ImageProperty, value); }
        }

        public string Description
        {
            get { return (string)GetValue(DescriptionProperty); }
            set { SetValue(DescriptionProperty, value); }
        }

        public DogControl()
        {
            InitializeComponent();

        }
    }
}
